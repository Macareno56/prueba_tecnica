using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repositories;

public sealed class ConductorRepository(LogisticsDbContext dbContext) : IConductorRepository
{
    public async Task<IReadOnlyList<Conductor>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Conductores.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Conductor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Conductores.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
