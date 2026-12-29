using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Pendientes.Queries.ConsultarPendientes;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/pendientes")]
public sealed class PendientesController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Pagina<EntregaDto>>> ConsultarPendientes([FromQuery] FiltroEntregas datos,
        [FromServices] IHandler<ConsultarPendientesQuery, Pagina<EntregaDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos), ct));
}
