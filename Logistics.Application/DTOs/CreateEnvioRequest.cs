namespace Logistics.Application.DTOs;

public sealed record CreateEnvioRequest(
    string NombreRemitente,
    string TelefonoRemitente,
    string DireccionRemitente,
    string NombreDestinatario,
    string TelefonoDestinatario,
    string DireccionDestinatario,
    decimal PesoKg,
    decimal LargoCm,
    decimal AnchoCm,
    decimal AltoCm,
    int TipoPaquete,
    int TipoServicio,
    string CiudadOrigen,
    string CiudadDestino);
