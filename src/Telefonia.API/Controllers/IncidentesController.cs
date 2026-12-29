using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Incidentes.Commands.RegistrarIncidente;
using Telefonia.Application.UseCases.Incidentes.Commands.RegistrarRecuperacion;
using Telefonia.Application.UseCases.Incidentes.Queries.ListarIncidentes;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/incidentes")]
public sealed class IncidentesController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoCierre>> RegistrarIncidente(
        [FromBody] ReporteIncidente datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarIncidenteCommand, ResultadoCierre> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPost("{id:long}/recuperacion")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoCierre>> RegistrarRecuperacion(
        long id,
        [FromBody] Recuperacion datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarRecuperacionCommand, ResultadoCierre> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(id, datos, clave), ct));

    [HttpGet]
    public async Task<ActionResult<Pagina<IncidenteDto>>> ListarIncidentes(
        [FromQuery] FiltroResoluciones datos,
        [FromServices] IHandler<ListarIncidentesQuery, Pagina<IncidenteDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));
}
