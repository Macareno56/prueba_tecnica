using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Logistics.Application.DTOs;
using Logistics.Tests.Integration.Infrastructure;

namespace Logistics.Tests.Integration.Api;

public sealed class ConductoresEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task GetConductores_DebeRetornarOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/conductores");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMetricas_SinConductores_DebeRetornarNotFound()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync($"/api/v1/conductores/{Guid.NewGuid()}/metricas");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
