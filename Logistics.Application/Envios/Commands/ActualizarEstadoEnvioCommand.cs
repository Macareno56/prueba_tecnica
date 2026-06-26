namespace Logistics.Application.Envios.Commands;

public sealed record ActualizarEstadoEnvioCommand(Guid EnvioId, int EstadoNuevo, string? Motivo, string UsuarioResponsable);
