using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces.Repositories;

public interface IVehiculoRepository
{
    Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehiculo>> GetDisponiblesAsync(CancellationToken cancellationToken = default);
    Task<Vehiculo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
