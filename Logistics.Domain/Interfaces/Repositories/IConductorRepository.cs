using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces.Repositories;

public interface IConductorRepository
{
    Task<IReadOnlyList<Conductor>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Conductor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
