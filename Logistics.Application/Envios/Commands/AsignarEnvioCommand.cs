namespace Logistics.Application.Envios.Commands;

public sealed record AsignarEnvioCommand(Guid EnvioId, Guid ConductorId, string UsuarioResponsable);
