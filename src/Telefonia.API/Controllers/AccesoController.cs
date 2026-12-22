namespace Telefonia.API.Controllers;

[ApiController]
[Route("api/acceso")]
[Authorize]
public sealed class AccesoController : ControllerBase
{
    [HttpPost("sesion")]
    [AllowAnonymous]
    public async Task<IActionResult> IniciarSesion([FromBody] IniciarSesionRequest datos,
        [FromServices] IHandler<IniciarSesionCommand, Ingreso> handler,
        [FromServices] EmisorJwt emisor,
        CancellationToken ct)
    {
        var ingreso = await handler.Handle(new IniciarSesionCommand(datos.Legajo, datos.Clave), ct);
        Response.Headers.Authorization = "Bearer " + emisor.Emitir(ingreso);
        return Ok(ingreso.Perfil);
    }

    [HttpGet("sesion")]
    public async Task<IActionResult> ConsultarSesion([FromServices] IHandler<ConsultarSesionQuery, Perfil> handler,
        CancellationToken ct)
    {
        return Ok(await handler.Handle(new ConsultarSesionQuery(), ct));
    }

    [HttpDelete("sesion")]
    public async Task<IActionResult> CerrarSesion([FromServices] IHandler<CerrarSesionCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new CerrarSesionCommand(), ct);
        return NoContent();
    }

    [HttpPut("clave")]
    public async Task<IActionResult> CambiarClave([FromBody] CambiarClaveRequest datos,
        [FromServices] IHandler<CambiarClaveCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new CambiarClaveCommand(datos.ClaveActual, datos.ClaveNueva), ct);
        return NoContent();
    }
}
