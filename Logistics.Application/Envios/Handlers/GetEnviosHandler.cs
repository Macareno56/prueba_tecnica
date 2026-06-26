using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Queries;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Envios.Handlers;

public sealed class GetEnviosHandler(IEnvioRepository envioRepository, IMapper mapper)
{
    public async Task<IReadOnlyList<EnvioDto>> Handle(GetEnviosQuery query, CancellationToken cancellationToken = default)
    {
        var envios = await envioRepository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<EnvioDto>>(envios);
    }
}
