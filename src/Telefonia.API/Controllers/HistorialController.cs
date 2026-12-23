using Telefonia.Application.UseCases.Historial.Queries.ConsultarHistorial;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/dispositivos/{id:long}/historial")]
public sealed class HistorialController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Consultar(long id,
        [FromServices] IHandler<ConsultarHistorialQuery, List<MovimientoDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id), ct));
}
