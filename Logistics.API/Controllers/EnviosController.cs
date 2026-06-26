using Asp.Versioning;
using FluentValidation;
using Logistics.Application.DTOs;
using Logistics.Application.Envios.Commands;
using Logistics.Application.Envios.Handlers;
using Logistics.Application.Envios.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/envios")]
public sealed class EnviosController(
    CrearEnvioHandler crearHandler,
    ActualizarEstadoEnvioHandler actualizarEstadoHandler,
    AsignarEnvioHandler asignarHandler,
    GetEnvioByCodigoHandler byCodigoHandler,
    GetEnviosHandler getAllHandler,
    GetEnviosAtrasadosHandler atrasadosHandler,
    IValidator<CrearEnvioCommand> crearValidator,
    IValidator<ActualizarEstadoEnvioCommand> estadoValidator,
    IValidator<AsignarEnvioCommand> asignarValidator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(EnvioDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Crear([FromBody] CreateEnvioRequest request, CancellationToken ct)
    {
        var command = new CrearEnvioCommand(
            request.NombreRemitente, request.TelefonoRemitente, request.DireccionRemitente,
            request.NombreDestinatario, request.TelefonoDestinatario, request.DireccionDestinatario,
            request.PesoKg, request.LargoCm, request.AnchoCm, request.AltoCm,
            request.TipoPaquete, request.TipoServicio, request.CiudadOrigen, request.CiudadDestino);

        await crearValidator.ValidateAndThrowAsync(command, ct);
        var result = await crearHandler.Handle(command, ct);

        return CreatedAtAction(nameof(GetByCodigo), new { version = "1.0", codigo = result.CodigoRastreo }, result);
    }

    [HttpGet("{codigo}")]
    [ProducesResponseType(typeof(EnvioDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCodigo([FromRoute] string codigo, CancellationToken ct)
    {
        var result = await byCodigoHandler.Handle(new GetEnvioByCodigoQuery(codigo), ct);
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EnvioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getAllHandler.Handle(new GetEnviosQuery(), ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}/estado")]
    [ProducesResponseType(typeof(EnvioDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CambiarEstado([FromRoute] Guid id, [FromBody] UpdateEstadoRequest request, CancellationToken ct)
    {
        var command = new ActualizarEstadoEnvioCommand(id, request.EstadoNuevo, request.Motivo, request.UsuarioResponsable);
        await estadoValidator.ValidateAndThrowAsync(command, ct);
        var result = await actualizarEstadoHandler.Handle(command, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}/asignar")]
    [ProducesResponseType(typeof(EnvioDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Asignar([FromRoute] Guid id, [FromBody] AsignarEnvioRequest request, CancellationToken ct)
    {
        var command = new AsignarEnvioCommand(id, request.ConductorId, request.UsuarioResponsable);
        await asignarValidator.ValidateAndThrowAsync(command, ct);
        var result = await asignarHandler.Handle(command, ct);
        return Ok(result);
    }

    [HttpGet("atrasados")]
    [ProducesResponseType(typeof(IReadOnlyList<EnvioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atrasados([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
    {
        var result = await atrasadosHandler.Handle(new GetEnviosAtrasadosQuery(from, to), ct);
        return Ok(result);
    }
}
