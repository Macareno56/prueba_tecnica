using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Application.Vehiculos.Queries;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Vehiculos.Handlers;

public sealed class GetVehiculosHandler(IVehiculoRepository vehiculoRepository, IMapper mapper)
{
    public async Task<IReadOnlyList<VehiculoDto>> Handle(GetVehiculosQuery query, CancellationToken cancellationToken = default)
    {
        var vehiculos = await vehiculoRepository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<VehiculoDto>>(vehiculos);
    }
}
