using Logistics.Domain.Entities;

namespace Logistics.Domain.Interfaces.Repositories;

public interface IEnvioRepository
{
    Task AddAsync(Envio envio, CancellationToken cancellationToken = default);
    Task<Envio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Envio?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<bool> ExistsCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Envio>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Envio>> GetAtrasadosAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
