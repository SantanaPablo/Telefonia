using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Lineas.Queries.ListarLineas;
using Telefonia.Application.UseCases.Lineas.Queries.ConsultarLinea;
using Telefonia.Application.UseCases.Lineas.Queries.ConsultarHistorialLinea;
using Telefonia.Application.UseCases.Lineas.Commands.RegistrarLinea;
using Telefonia.Application.UseCases.Lineas.Commands.CambiarEstadoLinea;
using Telefonia.Application.UseCases.Lineas.Commands.CambiarPlan;
using Telefonia.Application.UseCases.Lineas.Commands.CambiarUsoLinea;
using Telefonia.Application.UseCases.Lineas.Commands.AsignarLinea;
using Telefonia.Application.UseCases.Lineas.Commands.DesasignarLinea;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/lineas")]
public sealed class LineasController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagina<LineaDto>>> ListarLineas(
        [FromQuery] FiltroLineas datos,
        [FromServices] IHandler<ListarLineasQuery, Pagina<LineaDto>> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos), ct);
        return Ok(resultado);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<LineaDto>> ConsultarLinea(
        long id,
        [FromQuery] DateTimeOffset? fecha,
        [FromServices] IHandler<ConsultarLineaQuery, LineaDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, fecha), ct);
        return Ok(resultado);
    }

    [HttpGet("{id:long}/historial")]
    public async Task<ActionResult<HistorialLinea>> ConsultarHistorialLinea(
        long id,
        [FromServices] IHandler<ConsultarHistorialLineaQuery, HistorialLinea> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id), ct);
        return Ok(resultado);
    }

    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> RegistrarLinea(
        [FromBody] AltaLinea datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarLineaCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos, clave), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}/estado")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> CambiarEstadoLinea(
        long id,
        [FromBody] CambioEstadoLinea datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<CambiarEstadoLineaCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpPost("{id:long}/cambios-plan")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> CambiarPlan(
        long id,
        [FromBody] CambioPlan datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<CambiarPlanCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpPost("{id:long}/cambios-uso")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> CambiarUsoLinea(
        long id,
        [FromBody] CambioUso datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<CambiarUsoLineaCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpPost("{id:long}/asignaciones")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> AsignarLinea(
        long id,
        [FromBody] AsignacionSolicitada datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<AsignarLineaCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpPost("{id:long}/desasignacion")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<DesasignacionConfirmada>> DesasignarLinea(
        long id,
        [FromBody] DesasignacionSolicitada datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<DesasignarLineaCommand, DesasignacionConfirmada> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }
}
