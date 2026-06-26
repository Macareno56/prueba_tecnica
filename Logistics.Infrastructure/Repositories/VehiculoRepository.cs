using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repositories;

public sealed class VehiculoRepository(LogisticsDbContext dbContext) : IVehiculoRepository
{
    public async Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Vehiculos.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Vehiculo>> GetDisponiblesAsync(CancellationToken cancellationToken = default)
        => await dbContext.Vehiculos.Where(x => x.Activo).ToListAsync(cancellationToken);

    public Task<Vehiculo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Vehiculos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
