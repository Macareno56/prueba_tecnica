using AutoMapper;
using Logistics.Application.Common.Interfaces;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Commands;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Domain.Interfaces.Services;

namespace Logistics.Application.Envios.Handlers;

public sealed class AsignarEnvioHandler(
    IEnvioRepository envioRepository,
    IConductorRepository conductorRepository,
    IVehiculoRepository vehiculoRepository,
    IAsignacionService asignacionService,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    public async Task<EnvioDto> Handle(AsignarEnvioCommand command, CancellationToken cancellationToken = default)
    {
        var envio = await envioRepository.GetByIdAsync(command.EnvioId, cancellationToken)
            ?? throw new NotFoundException("Envio no encontrado.");

        var conductor = await conductorRepository.GetByIdAsync(command.ConductorId, cancellationToken)
            ?? throw new NotFoundException("Conductor no encontrado.");

        if (!conductor.Activo)
            throw new BusinessRuleException("El conductor debe estar activo.");

        var disponibles = await vehiculoRepository.GetDisponiblesAsync(cancellationToken);
        var vehiculo = asignacionService.SeleccionarVehiculoConMenorCarga(disponibles, envio.Paquete);

        vehiculo.AsignarCarga(envio.Paquete.PesoKg, envio.Paquete.VolumenM3);
        conductor.AsignarVehiculo(vehiculo.Id);
        envio.Asignar(conductor.Id, vehiculo.Id, command.UsuarioResponsable);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<EnvioDto>(envio);
    }
}
