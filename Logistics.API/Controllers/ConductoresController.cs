using Asp.Versioning;
using Logistics.Application.Conductores.Handlers;
using Logistics.Application.Conductores.Queries;
using Logistics.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/conductores")]
public sealed class ConductoresController(GetConductoresHandler getConductoresHandler, GetConductorMetricasHandler metricasHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getConductoresHandler.Handle(new GetConductoresQuery(), ct);
        return Ok(result.Select(c => new { c.Id, c.Nombre, c.Activo, c.VehiculoAsignadoId }));
    }

    [HttpGet("{id:guid}/metricas")]
    [ProducesResponseType(typeof(ConductorMetricasDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Metricas([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await metricasHandler.Handle(new GetConductorMetricasQuery(id), ct);
        return Ok(result);
    }
}
