using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs;

public sealed record EnvioDto(
    Guid Id,
    string CodigoRastreo,
    DateTime FechaCreacion,
    EstadoEnvio Estado,
    PersonaDto Remitente,
    PersonaDto Destinatario,
    PaqueteDto Paquete,
    TipoServicio TipoServicio,
    string CiudadOrigen,
    string CiudadDestino,
    decimal Tarifa,
    Guid? ConductorAsignado,
    Guid? VehiculoAsignado,
    DateTime FechaCompromiso);
