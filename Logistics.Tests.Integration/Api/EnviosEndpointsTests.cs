using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Logistics.Application.DTOs;
using Logistics.Tests.Integration.Infrastructure;

namespace Logistics.Tests.Integration.Api;

public sealed class EnviosEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task CrearEnvio_DebeRetornarCreated()
    {
        var client = factory.CreateClient();

        var request = new CreateEnvioRequest(
            "Remitente Uno", "3001234567", "Calle 10",
            "Destinatario Uno", "3007654321", "Carrera 20",
            3, 20, 20, 20,
            2, 1,
            "Bogota", "Cali");

        var response = await client.PostAsJsonAsync("/api/v1/envios", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetEnvios_DebeRetornarOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/envios");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CambiarEstado_ConIdInexistente_DebeRetornarNotFound()
    {
        var client = factory.CreateClient();
        var payload = new UpdateEstadoRequest(5, "Cancelado por prueba", "tester");
        var response = await client.PutAsJsonAsync($"/api/v1/envios/{Guid.NewGuid()}/estado", payload);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
