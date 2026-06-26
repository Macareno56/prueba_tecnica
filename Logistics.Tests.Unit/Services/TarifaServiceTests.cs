using FluentAssertions;
using Logistics.Domain.Enums;
using Logistics.Domain.Services;

namespace Logistics.Tests.Unit.Services;

public sealed class TarifaServiceTests
{
    [Fact]
    public void Calcular_DebeAplicarRecargosCorrectamente()
    {
        var service = new TarifaService();

        var tarifa = service.Calcular(TipoServicio.EXPRESS, 5m, TipoPaquete.FRAGIL, "Bogota", "Medellin");

        tarifa.Should().Be(40950m);
    }
}
