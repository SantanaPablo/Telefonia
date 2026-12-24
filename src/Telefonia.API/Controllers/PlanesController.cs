using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Planes.Commands.RegistrarPlan;
using Telefonia.Application.UseCases.Planes.Commands.EditarPlan;
using Telefonia.Application.UseCases.Planes.Queries.ListarPlanes;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/planes")]
public sealed class PlanesController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> RegistrarPlan(
        [FromBody] DatosPlan datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarPlanCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos, clave), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> EditarPlan(
        long id,
        [FromBody] DatosPlan datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<EditarPlanCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpGet("~/api/lineas/planes")]
    public async Task<ActionResult<Pagina<PlanDto>>> ListarPlanes(
        [FromQuery] long? prestadorId, [FromQuery] int? pagina, [FromQuery] int? tamano,
        [FromServices] IHandler<ListarPlanesQuery, Pagina<PlanDto>> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(prestadorId, pagina ?? 1, tamano ?? 25), ct);
        return Ok(resultado);
    }
}
