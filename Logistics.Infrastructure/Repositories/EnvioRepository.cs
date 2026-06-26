using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repositories;

public sealed class EnvioRepository(LogisticsDbContext dbContext) : IEnvioRepository
{
    public Task AddAsync(Envio envio, CancellationToken cancellationToken = default)
        => dbContext.Envios.AddAsync(envio, cancellationToken).AsTask();

    public Task<Envio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Envios
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Envio?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        => dbContext.Envios
            .Include(e => e.HistorialEstados)
            .FirstOrDefaultAsync(x => x.CodigoRastreo.Value == codigo, cancellationToken);

    public Task<bool> ExistsCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        => dbContext.Envios.AnyAsync(x => x.CodigoRastreo.Value == codigo, cancellationToken);

    public async Task<IReadOnlyList<Envio>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Envios.AsNoTracking().Include(e => e.HistorialEstados).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Envio>> GetAtrasadosAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var data = await dbContext.Envios.AsNoTracking().Include(e => e.HistorialEstados).ToListAsync(cancellationToken);
        return data.Where(e => e.FechaCreacion.Date >= from.Date && e.FechaCreacion.Date <= to.Date && e.EstaAtrasado(DateTime.UtcNow)).ToList();
    }
}
