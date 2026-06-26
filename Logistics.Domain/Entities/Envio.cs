using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Envio
{
    public Guid Id { get; private set; }
    public CodigoRastreo CodigoRastreo { get; private set; } = new("CM-AAAAAAAA");
    public DateTime FechaCreacion { get; private set; }
    public EstadoEnvio Estado { get; private set; }
    public Remitente Remitente { get; private set; } = null!;
    public Destinatario Destinatario { get; private set; } = null!;
    public Paquete Paquete { get; private set; } = null!;
    public TipoServicio TipoServicio { get; private set; }
    public Ciudad CiudadOrigen { get; private set; } = null!;
    public Ciudad CiudadDestino { get; private set; } = null!;
    public decimal Tarifa { get; private set; }
    public Guid? ConductorAsignadoId { get; private set; }
    public Guid? VehiculoAsignadoId { get; private set; }
    public DateTime FechaCompromiso { get; private set; }
    public List<HistorialEstado> HistorialEstados { get; private set; } = [];

    private Envio() { }

    public Envio(
        Guid id,
        CodigoRastreo codigoRastreo,
        Remitente remitente,
        Destinatario destinatario,
        Paquete paquete,
        TipoServicio tipoServicio,
        Ciudad ciudadOrigen,
        Ciudad ciudadDestino,
        decimal tarifa,
        DateTime fechaCompromiso)
    {
        Id = id;
        CodigoRastreo = codigoRastreo;
        FechaCreacion = DateTime.UtcNow;
        Estado = EstadoEnvio.CREADO;
        Remitente = remitente;
        Destinatario = destinatario;
        Paquete = paquete;
        TipoServicio = tipoServicio;
        CiudadOrigen = ciudadOrigen;
        CiudadDestino = ciudadDestino;
        Tarifa = tarifa;
        FechaCompromiso = fechaCompromiso;
    }

    public void Asignar(Guid conductorId, Guid vehiculoId, string usuario)
    {
        if (Estado != EstadoEnvio.CREADO)
        {
            throw new BusinessRuleException("Solo se puede asignar un envio en estado CREADO.");
        }

        ConductorAsignadoId = conductorId;
        VehiculoAsignadoId = vehiculoId;
        CambiarEstadoInterno(EstadoEnvio.ASIGNADO, null, usuario);
    }

    public void CambiarEstado(EstadoEnvio nuevoEstado, string? motivo, string usuario)
    {
        if (Estado == EstadoEnvio.ENTREGADO)
        {
            throw new BusinessRuleException("No se puede cambiar estado de un envio ENTREGADO.");
        }

        if (nuevoEstado == EstadoEnvio.CANCELADO)
        {
            if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length < 5)
                throw new BusinessRuleException("Motivo obligatorio con minimo 5 caracteres al cancelar.");

            CambiarEstadoInterno(nuevoEstado, motivo, usuario);
            return;
        }

        var valid = Estado switch
        {
            EstadoEnvio.CREADO => nuevoEstado == EstadoEnvio.ASIGNADO,
            EstadoEnvio.ASIGNADO => nuevoEstado == EstadoEnvio.EN_TRANSITO,
            EstadoEnvio.EN_TRANSITO => nuevoEstado == EstadoEnvio.ENTREGADO,
            _ => false
        };

        if (!valid)
        {
            throw new BusinessRuleException($"Transicion invalida de {Estado} a {nuevoEstado}.");
        }

        CambiarEstadoInterno(nuevoEstado, motivo, usuario);
    }

    public bool EstaAtrasado(DateTime fechaCorteUtc) =>
        Estado != EstadoEnvio.ENTREGADO && Estado != EstadoEnvio.CANCELADO && FechaCompromiso.Date < fechaCorteUtc.Date;

    private void CambiarEstadoInterno(EstadoEnvio nuevoEstado, string? motivo, string usuario)
    {
        var anterior = Estado;
        Estado = nuevoEstado;
        HistorialEstados.Add(new HistorialEstado(Id, anterior, nuevoEstado, motivo, usuario));
    }
}
