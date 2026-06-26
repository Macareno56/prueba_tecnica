using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Application.Vehiculos.Queries;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Vehiculos.Handlers;

public sealed class GetVehiculosDisponiblesHandler(IVehiculoRepository vehiculoRepository, IMapper mapper)
{
    public async Task<IReadOnlyList<VehiculoDto>> Handle(GetVehiculosDisponiblesQuery query, CancellationToken cancellationToken = default)
    {
        var vehiculos = await vehiculoRepository.GetDisponiblesAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<VehiculoDto>>(vehiculos);
    }
}
