using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Queries;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Envios.Handlers;

public sealed class GetEnviosAtrasadosHandler(IEnvioRepository envioRepository, IMapper mapper)
{
    public async Task<IReadOnlyList<EnvioDto>> Handle(GetEnviosAtrasadosQuery query, CancellationToken cancellationToken = default)
    {
        var envios = await envioRepository.GetAtrasadosAsync(query.From, query.To, cancellationToken);
        return mapper.Map<IReadOnlyList<EnvioDto>>(envios);
    }
}
