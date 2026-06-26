namespace Logistics.Application.DTOs;

public sealed record UpdateEstadoRequest(int EstadoNuevo, string? Motivo, string UsuarioResponsable);
