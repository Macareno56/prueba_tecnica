using Logistics.Application.Conductores.Queries;
using Logistics.Domain.Entities;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Conductores.Handlers;

public sealed class GetConductoresHandler(IConductorRepository conductorRepository)
{
    public Task<IReadOnlyList<Conductor>> Handle(GetConductoresQuery query, CancellationToken cancellationToken = default)
        => conductorRepository.GetAllAsync(cancellationToken);
}
