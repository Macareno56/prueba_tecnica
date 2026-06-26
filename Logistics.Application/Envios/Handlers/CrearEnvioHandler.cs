using AutoMapper;
using Logistics.Application.Common.Interfaces;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Commands;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Interfaces.Repositories;
using Logistics.Domain.Interfaces.Services;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Envios.Handlers;

public sealed class CrearEnvioHandler(
    IEnvioRepository envioRepository,
    ITarifaService tarifaService,
    IBusinessDaysCalculator businessDaysCalculator,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    public async Task<EnvioDto> Handle(CrearEnvioCommand command, CancellationToken cancellationToken = default)
    {
        var tipoServicio = (TipoServicio)command.TipoServicio;
        var tipoPaquete = (TipoPaquete)command.TipoPaquete;

        var codigo = await GenerateUniqueCode(cancellationToken);
        var remitente = new Remitente(command.NombreRemitente, new Telefono(command.TelefonoRemitente), new Direccion(command.DireccionRemitente));
        var destinatario = new Destinatario(command.NombreDestinatario, new Telefono(command.TelefonoDestinatario), new Direccion(command.DireccionDestinatario));
        var paquete = new Paquete(command.PesoKg, command.LargoCm, command.AnchoCm, command.AltoCm, tipoPaquete);
        var origen = new Ciudad(command.CiudadOrigen);
        var destino = new Ciudad(command.CiudadDestino);

        var tarifa = tarifaService.Calcular(tipoServicio, paquete.PesoKg, tipoPaquete, origen.Value, destino.Value);
        var slaBusinessDays = tipoServicio switch
        {
            TipoServicio.ESTANDAR => 5,
            TipoServicio.EXPRESS => 2,
            TipoServicio.MISMO_DIA => 0,
            _ => 5
        };

        var envio = new Envio(
            Guid.NewGuid(),
            codigo,
            remitente,
            destinatario,
            paquete,
            tipoServicio,
            origen,
            destino,
            tarifa,
            businessDaysCalculator.AddBusinessDays(DateTime.UtcNow, slaBusinessDays));

        await envioRepository.AddAsync(envio, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<EnvioDto>(envio);
    }

    private async Task<CodigoRastreo> GenerateUniqueCode(CancellationToken ct)
    {
        for (var i = 0; i < 15; i++)
        {
            var code = CodigoRastreo.NewCode();
            if (!await envioRepository.ExistsCodigoAsync(code.Value, ct))
            {
                return code;
            }
        }

        throw new ConflictException("No fue posible generar codigo de rastreo unico.");
    }
}
