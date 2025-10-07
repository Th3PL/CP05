using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using OpenXmlPowerTools;
using RM550366.Data;
using RM550366.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Business
{
    public class OrdemServicoService
    {

        private readonly ApplicationDbContext _db;

        public OrdemServicoService(ApplicationDbContext db)
        {
            _db = db;
        }

        // ------------------- READS -------------------

        public async Task<OrdemServico?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _db.OrdemServico
                .AsNoTracking()
                .Include(o => o.Mecanico) // remova se preferir carregar sob demanda
                .FirstOrDefaultAsync(o => o.Id == id, ct);
        }

        public async Task<IReadOnlyList<OrdemServico>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.OrdemServico
                .AsNoTracking()
                .Include(o => o.Mecanico)
                .OrderBy(o => o.Inicio)
                .ToListAsync(ct);
        }


        public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
            _db.OrdemServico.AnyAsync(o => o.Id == id, ct);


        // ------------------- CREATE -------------------

        public async Task<OrdemServico> CreateAsync(OrdemServico ordem, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(ordem);
            ValidarCampos(ordem);

            // FK deve existir
            var mecanicoExiste = await _db.Mecanicos.AnyAsync(m => m.Id == ordem.MecanicoId, ct);
            if (!mecanicoExiste)
                throw new InvalidOperationException("Mecânico informado não existe.");

            // Regra: não permitir alocar o mesmo mecânico em período sobreposto
            var haConflito = await ExisteConflitoDeHorarioAsync(ordem.MecanicoId, ordem.Inicio, ordem.PrevisaoDeEntrega, null, ct);
            if (haConflito)
                throw new InvalidOperationException("Já existe uma ordem para este mecânico que conflita com o período informado.");

            if (ordem.Id == Guid.Empty)
                ordem.Id = Guid.NewGuid();

            _db.OrdemServico.Add(ordem);
            await _db.SaveChangesAsync(ct);
            return ordem;
        }

        // ------------------- UPDATE -------------------

        public async Task<bool> UpdateAsync(OrdemServico ordem, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(ordem);
            if (ordem.Id == Guid.Empty) return false;

            var existente = await _db.OrdemServico
                .FirstOrDefaultAsync(o => o.Id == ordem.Id, ct);

            if (existente is null) return false;

            ValidarCampos(ordem);

            // Se trocar mecânico ou período, validar FK e conflito
            if (existente.MecanicoId != ordem.MecanicoId)
            {
                var mecanicoExiste = await _db.Mecanicos.AnyAsync(m => m.Id == ordem.MecanicoId, ct);
                if (!mecanicoExiste)
                    throw new InvalidOperationException("Mecânico informado não existe.");
            }

            var haConflito = await ExisteConflitoDeHorarioAsync(
                ordem.MecanicoId,
                ordem.Inicio,
                ordem.PrevisaoDeEntrega,
                ignorarOrdemId: ordem.Id,
                ct);

            if (haConflito)
                throw new InvalidOperationException("Conflito de horário: já existe ordem para este mecânico neste período.");

            // Atualiza campos editáveis
            existente.Inicio = ordem.Inicio;
            existente.PrevisaoDeEntrega = ordem.PrevisaoDeEntrega;
            existente.Descricao = ordem.Descricao;
            existente.MecanicoId = ordem.MecanicoId;

            await _db.SaveChangesAsync(ct);
            return true;
        }

        // ------------------- DELETE -------------------

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _db.OrdemServico.FindAsync(new object[] { id }, ct);
            if (entity is null) return false;

            _db.OrdemServico.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        // ------------------- Helpers -------------------

        private static void ValidarCampos(OrdemServico ordem)
        {
            if (ordem.MecanicoId == Guid.Empty)
                throw new ArgumentException("Mecânico é obrigatório.", nameof(ordem));

            if (string.IsNullOrWhiteSpace(ordem.Descricao))
                throw new ArgumentException("Descrição é obrigatória.", nameof(ordem));

            if (ordem.PrevisaoDeEntrega <= ordem.Inicio)
                throw new ArgumentException("A previsão de entrega deve ser posterior ao início.", nameof(ordem));
        }

        /// <summary>
        /// Verifica se há qualquer OS do mesmo mecânico cujo intervalo [Inicio, Fim) se sobreponha ao intervalo informado.
        /// </summary>
        private Task<bool> ExisteConflitoDeHorarioAsync(
            Guid mecanicoId,
            DateTime inicio,
            DateTime fim,
            Guid? ignorarOrdemId,
            CancellationToken ct)
        {
            // Regra de interseção de intervalo:
            // A interseção existe quando (novo.Inicio < existente.Fim) && (novo.Fim > existente.Inicio)
            var query = _db.OrdemServico
                .AsNoTracking()
                .Where(o => o.MecanicoId == mecanicoId
                            && inicio < o.PrevisaoDeEntrega
                            && fim > o.Inicio);

            if (ignorarOrdemId.HasValue)
                query = query.Where(o => o.Id != ignorarOrdemId.Value);

            return query.AnyAsync(ct);
        }

    }
}
