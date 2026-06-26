using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities;

public sealed class HistorialEstado
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid EnvioId { get; private set; }
    public EstadoEnvio EstadoAnterior { get; private set; }
    public EstadoEnvio EstadoNuevo { get; private set; }
    public DateTime FechaCambio { get; private set; }
    public string? Motivo { get; private set; }
    public string UsuarioResponsable { get; private set; } = string.Empty;

    private HistorialEstado() { }

    public HistorialEstado(Guid envioId, EstadoEnvio estadoAnterior, EstadoEnvio estadoNuevo, string? motivo, string usuarioResponsable)
    {
        EnvioId = envioId;
        EstadoAnterior = estadoAnterior;
        EstadoNuevo = estadoNuevo;
        FechaCambio = DateTime.UtcNow;
        Motivo = motivo;
        UsuarioResponsable = usuarioResponsable;
    }
}
