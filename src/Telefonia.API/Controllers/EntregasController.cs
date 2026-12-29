using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Entregas.Commands.RegistrarEntrega;
using Telefonia.Application.UseCases.Entregas.Commands.RegistrarDespacho;
using Telefonia.Application.UseCases.Entregas.Commands.RegistrarEntregas;
using Telefonia.Application.UseCases.Entregas.Commands.RegistrarRecepcion;
using Telefonia.Application.UseCases.Entregas.Queries.ListarEntregas;
using Telefonia.Application.UseCases.Entregas.Queries.ConsultarEntrega;
using Telefonia.Application.UseCases.Entregas.Queries.RevisarEntregas;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/entregas")]
public sealed class EntregasController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoEntregas>> RegistrarEntrega([FromBody] Salida datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarEntregaCommand, ResultadoEntregas> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPost("despachos")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoEntregas>> RegistrarDespacho([FromBody] Salida datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarDespachoCommand, ResultadoEntregas> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPost("lotes")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoEntregas>> RegistrarEntregas([FromBody] LoteEntregas datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarEntregasCommand, ResultadoEntregas> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPost("{id:long}/recepcion")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoEntregas>> RegistrarRecepcion(long id, [FromBody] Recepcion datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarRecepcionCommand, ResultadoEntregas> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id, datos, clave), ct));

    [HttpGet]
    public async Task<ActionResult<Pagina<EntregaDto>>> ListarEntregas([FromQuery] FiltroEntregas datos,
        [FromServices] IHandler<ListarEntregasQuery, Pagina<EntregaDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EntregaDto>> ConsultarEntrega(long id,
        [FromServices] IHandler<ConsultarEntregaQuery, EntregaDto> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id), ct));

    [HttpPost("lotes/revision")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<RevisionEntregas>> RevisarEntregas([FromBody] List<Salida> datos,
        [FromServices] IHandler<RevisarEntregasQuery, RevisionEntregas> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));
}
