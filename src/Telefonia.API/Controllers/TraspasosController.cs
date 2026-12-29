using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Traspasos.Commands.RegistrarTraspaso;
using Telefonia.Application.UseCases.Traspasos.Queries.ListarTraspasos;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/traspasos")]
public sealed class TraspasosController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<ResultadoCierre>> RegistrarTraspaso(
        [FromBody] SolicitudTraspaso datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarTraspasoCommand, ResultadoCierre> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpGet]
    public async Task<ActionResult<Pagina<TraspasoDto>>> ListarTraspasos(
        [FromQuery] FiltroResoluciones datos,
        [FromServices] IHandler<ListarTraspasosQuery, Pagina<TraspasoDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));
}
