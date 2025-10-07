using RM550366.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Business
{
    public interface IOrdemServicoService
    {

        Task<OrdemServico?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<OrdemServico>> GetAllAsync(CancellationToken ct = default);

        Task<OrdemServico> CreateAsync(OrdemServico ordem, CancellationToken ct = default);
        Task<bool> UpdateAsync(OrdemServico ordem, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);

        Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);

    }
}
