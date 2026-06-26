using Logistics.Application.Common.Interfaces;
using Logistics.Infrastructure.Persistence;

namespace Logistics.Infrastructure.UnitOfWork;

public sealed class EfUnitOfWork(LogisticsDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => dbContext.SaveChangesAsync(cancellationToken);
}
