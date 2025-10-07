using Microsoft.EntityFrameworkCore;
using RM550366.Data;
using RM550366.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Business
{
    public class MecanicoService : IMecanicoService
    {

        private readonly ApplicationDbContext _db;

        public MecanicoService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Mecanico?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _db.Mecanicos
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<IReadOnlyList<Mecanico>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Mecanicos
                .AsNoTracking()
                .OrderBy(m => m.Name)
                .ToListAsync(ct);
        }

        public async Task<Mecanico> CreateAsync(Mecanico mecanico, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(mecanico);

            if (string.IsNullOrWhiteSpace(mecanico.Name))
                throw new ArgumentException("Nome do mecânico é obrigatório.", nameof(mecanico));

            if (mecanico.Id == Guid.Empty)
                mecanico.Id = Guid.NewGuid();

            _db.Mecanicos.Add(mecanico);
            await _db.SaveChangesAsync(ct);

            return mecanico;
        }

        public async Task<bool> UpdateAsync(Mecanico mecanico, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(mecanico);
            if (mecanico.Id == Guid.Empty) return false;

            var existing = await _db.Mecanicos
                .FirstOrDefaultAsync(m => m.Id == mecanico.Id, ct);

            if (existing is null) return false;

            if (string.IsNullOrWhiteSpace(mecanico.Name))
                throw new ArgumentException("Nome do mecânico é obrigatório.", nameof(mecanico));

            // Atualize apenas os campos que podem mudar (evita sobrescrever navegações por engano)
            existing.Name = mecanico.Name;

            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _db.Mecanicos.FindAsync(new object[] { id }, ct);
            if (entity is null) return false;

            
            var hasOrdens = await _db.Entry(entity)
                 .Collection(m => m.OrdensServico)
                 .Query()
                 .AnyAsync(ct);
             if (hasOrdens)
                 throw new InvalidOperationException("Não é possível excluir um mecânico com ordens de serviço vinculadas.");

            _db.Mecanicos.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        {
            return _db.Mecanicos.AnyAsync(m => m.Id == id, ct);
        }

    }
}
