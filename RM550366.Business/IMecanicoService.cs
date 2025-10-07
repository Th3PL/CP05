using RM550366.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Business
{
    public interface IMecanicoService
    {

        Task<Mecanico?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IReadOnlyList<Mecanico>> GetAllAsync(CancellationToken ct = default);

        Task<Mecanico> CreateAsync(Mecanico mecanico, CancellationToken ct = default);
        Task<bool> UpdateAsync(Mecanico mecanico, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);

        Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);

    }
}
