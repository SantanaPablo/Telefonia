namespace Telefonia.API.Controllers;

[ApiController]
[Route("api/auditoria")]
[Authorize(Roles = Permisos.Admin)]
public sealed class AuditoriaController : ControllerBase
{
    [HttpGet("cambios")]
    public async Task<IActionResult> ConsultarAuditoria(DateTime? desde,
        DateTime? hasta,
        long? operador,
        string? legajo,
        string? modulo,
        string? accion,
        long? referencia,
        [FromServices] IHandler<ConsultarAuditoriaQuery, List<Cambio>> handler,
        CancellationToken ct)
    {
        return Ok(await handler.Handle(new ConsultarAuditoriaQuery(desde, hasta, operador, legajo, modulo, accion, referencia), ct));
    }

    [HttpGet("accesos")]
    public async Task<IActionResult> ConsultarEventosAcceso(DateTime? desde,
        DateTime? hasta,
        long? cuenta,
        string? resultado,
        [FromServices] IHandler<ConsultarEventosAccesoQuery, List<AccesoDto>> handler,
        CancellationToken ct)
    {
        return Ok(await handler.Handle(new ConsultarEventosAccesoQuery(desde, hasta, cuenta, resultado), ct));
    }
}
