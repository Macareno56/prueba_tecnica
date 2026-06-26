using AutoMapper;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Queries;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Envios.Handlers;

public sealed class GetEnvioByCodigoHandler(IEnvioRepository envioRepository, IMapper mapper)
{
    public async Task<EnvioDto> Handle(GetEnvioByCodigoQuery query, CancellationToken cancellationToken = default)
    {
        var envio = await envioRepository.GetByCodigoAsync(query.Codigo, cancellationToken)
            ?? throw new NotFoundException("Envio no encontrado por codigo.");

        return mapper.Map<EnvioDto>(envio);
    }
}
