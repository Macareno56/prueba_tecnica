using FluentAssertions;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Tests.Unit.Services;

public sealed class EnvioDomainRulesTests
{
    [Fact]
    public void CambiarEstado_AEntregadoDesdeEnTransito_DebeFuncionar()
    {
        var envio = BuildEnvio();
        envio.Asignar(Guid.NewGuid(), Guid.NewGuid(), "qa");
        envio.CambiarEstado(EstadoEnvio.EN_TRANSITO, null, "qa");

        envio.CambiarEstado(EstadoEnvio.ENTREGADO, null, "qa");

        envio.Estado.Should().Be(EstadoEnvio.ENTREGADO);
    }

    [Fact]
    public void CancelarSinMotivo_DebeFallar()
    {
        var envio = BuildEnvio();

        var act = () => envio.CambiarEstado(EstadoEnvio.CANCELADO, "abc", "qa");

        act.Should().Throw<BusinessRuleException>();
    }

    private static Envio BuildEnvio()
    {
        return new Envio(
            Guid.NewGuid(),
            new CodigoRastreo("CM-ABCDEFG2"),
            new Remitente("A", new Telefono("3001234567"), new Direccion("Calle 1")),
            new Destinatario("B", new Telefono("3007654321"), new Direccion("Carrera 2")),
            new Paquete(2, 10, 10, 10, TipoPaquete.PAQUETE),
            TipoServicio.ESTANDAR,
            new Ciudad("Bogota"),
            new Ciudad("Cali"),
            17000,
            DateTime.UtcNow.AddDays(5));
    }
}
