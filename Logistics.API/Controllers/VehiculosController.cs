using Asp.Versioning;
using Logistics.Application.Vehiculos.Handlers;
using Logistics.Application.Vehiculos.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/vehiculos")]
public sealed class VehiculosController(GetVehiculosHandler getVehiculosHandler, GetVehiculosDisponiblesHandler getDisponiblesHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getVehiculosHandler.Handle(new GetVehiculosQuery(), ct);
        return Ok(result);
    }

    [HttpGet("disponibles")]
    public async Task<IActionResult> GetDisponibles(CancellationToken ct)
    {
        var result = await getDisponiblesHandler.Handle(new GetVehiculosDisponiblesQuery(), ct);
        return Ok(result);
    }
}
