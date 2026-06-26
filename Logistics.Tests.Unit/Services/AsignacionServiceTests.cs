using FluentAssertions;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;

namespace Logistics.Tests.Unit.Services;

public sealed class AsignacionServiceTests
{
    [Fact]
    public void SeleccionarVehiculoConMenorCarga_DebeRetornarVehiculoValido()
    {
        var service = new AsignacionService();
        var paquete = new Paquete(10, 20, 20, 20, TipoPaquete.PAQUETE);

        var v1 = new Vehiculo(Guid.NewGuid(), "AAA-111", 200, 5);
        var v2 = new Vehiculo(Guid.NewGuid(), "BBB-222", 200, 5);
        v1.AsignarCarga(20, 1);
        v2.AsignarCarga(5, 0.5m);

        var selected = service.SeleccionarVehiculoConMenorCarga([v1, v2], paquete);

        selected.Id.Should().Be(v2.Id);
    }

    [Fact]
    public void SeleccionarVehiculoConMenorCarga_SinCapacidad_DebeFallar()
    {
        var service = new AsignacionService();
        var paquete = new Paquete(100, 200, 200, 200, TipoPaquete.PAQUETE);
        var v1 = new Vehiculo(Guid.NewGuid(), "AAA-111", 10, 0.1m);

        var act = () => service.SeleccionarVehiculoConMenorCarga([v1], paquete);

        act.Should().Throw<BusinessRuleException>();
    }
}
