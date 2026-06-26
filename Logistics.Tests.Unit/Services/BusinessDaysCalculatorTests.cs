using FluentAssertions;
using Logistics.Domain.Services;

namespace Logistics.Tests.Unit.Services;

public sealed class BusinessDaysCalculatorTests
{
    [Fact]
    public void AddBusinessDays_DebeOmitirFinesDeSemanaYFestivos()
    {
        var calc = new BusinessDaysCalculator();

        var result = calc.AddBusinessDays(new DateTime(2026, 6, 26), 2);

        result.Should().Be(new DateTime(2026, 7, 1));
    }
}
