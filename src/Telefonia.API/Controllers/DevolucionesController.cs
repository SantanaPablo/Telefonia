using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Devoluciones.Commands.RegistrarDevolucion;
using Telefonia.Application.UseCases.Devoluciones.Queries.RevisarDevoluciones;
using Telefonia.Application.UseCases.Devoluciones.Commands.RegistrarDevoluciones;
using Telefonia.Application.UseCases.Devoluciones.Queries.ListarDevoluciones;
using Telefonia.Application.UseCases.Devoluciones.Queries.ListarDevolucionesPendientes;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/devoluciones")]
public sealed class DevolucionesController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoCierre>> RegistrarDevolucion(
        [FromBody] FilaDevolucion datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarDevolucionCommand, ResultadoCierre> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPost("lotes/revision")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<RevisionDevoluciones>> RevisarDevoluciones(
        [FromBody] List<FilaDevolucion> datos,
        [FromServices] IHandler<RevisarDevolucionesQuery, RevisionDevoluciones> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));

    [HttpPost("lotes")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoCierre>> RegistrarDevoluciones(
        [FromBody] LoteDevoluciones datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarDevolucionesCommand, ResultadoCierre> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpGet]
    public async Task<ActionResult<Pagina<DevolucionDto>>> ListarDevoluciones(
        [FromQuery] FiltroResoluciones datos,
        [FromServices] IHandler<ListarDevolucionesQuery, Pagina<DevolucionDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));

    [HttpGet("pendientes")]
    public async Task<ActionResult<Pagina<EntregaDto>>> ListarDevolucionesPendientes(
        [FromQuery] FiltroEntregas datos,
        [FromServices] IHandler<ListarDevolucionesPendientesQuery, Pagina<EntregaDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));
}
