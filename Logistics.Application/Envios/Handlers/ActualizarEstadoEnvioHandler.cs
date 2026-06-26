using AutoMapper;
using Logistics.Application.Common.Interfaces;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Commands;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Repositories;

namespace Logistics.Application.Envios.Handlers;

public sealed class ActualizarEstadoEnvioHandler(IEnvioRepository envioRepository, IVehiculoRepository vehiculoRepository, IUnitOfWork unitOfWork, IMapper mapper)
{
    public async Task<EnvioDto> Handle(ActualizarEstadoEnvioCommand command, CancellationToken cancellationToken = default)
    {
        var envio = await envioRepository.GetByIdAsync(command.EnvioId, cancellationToken)
            ?? throw new NotFoundException("Envio no encontrado.");

        var estadoNuevo = (EstadoEnvio)command.EstadoNuevo;
        var eraCancelado = envio.Estado == EstadoEnvio.CANCELADO;

        envio.CambiarEstado(estadoNuevo, command.Motivo, command.UsuarioResponsable);

        if (!eraCancelado && estadoNuevo == EstadoEnvio.CANCELADO && envio.VehiculoAsignadoId.HasValue)
        {
            var vehiculo = await vehiculoRepository.GetByIdAsync(envio.VehiculoAsignadoId.Value, cancellationToken);
            vehiculo?.LiberarCarga(envio.Paquete.PesoKg, envio.Paquete.VolumenM3);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<EnvioDto>(envio);
    }
}
