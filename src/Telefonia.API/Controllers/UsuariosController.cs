namespace Telefonia.API.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = Permisos.Admin)]
public sealed class UsuariosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CrearUsuario([FromBody] CrearUsuarioRequest datos,
        [FromServices] IHandler<CrearUsuarioCommand, long> handler,
        CancellationToken ct)
    {
        var id = await handler.Handle(new CrearUsuarioCommand(datos.Legajo, datos.Nombre, datos.Correo, datos.Rol, datos.Clave), ct);
        return CreatedAtAction(nameof(ConsultarUsuario), new { id }, new { id });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> EditarUsuario(long id,
        [FromBody] EditarUsuarioRequest datos,
        [FromServices] IHandler<EditarUsuarioCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new EditarUsuarioCommand(id, datos.Legajo, datos.Nombre, datos.Correo), ct);
        return NoContent();
    }

    [HttpPut("{id:long}/rol")]
    public async Task<IActionResult> CambiarRol(long id,
        [FromBody] CambiarRolRequest datos,
        [FromServices] IHandler<CambiarRolCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new CambiarRolCommand(id, datos.Rol), ct);
        return NoContent();
    }

    [HttpPost("{id:long}/desactivacion")]
    public async Task<IActionResult> DesactivarUsuario(long id,
        [FromServices] IHandler<DesactivarUsuarioCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new DesactivarUsuarioCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:long}/reactivacion")]
    public async Task<IActionResult> ReactivarUsuario(long id,
        [FromServices] IHandler<ReactivarUsuarioCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new ReactivarUsuarioCommand(id), ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> ListarUsuarios(string? buscar,
        bool? activo,
        [FromServices] IHandler<ListarUsuariosQuery, List<Ficha>> handler,
        CancellationToken ct)
    {
        return Ok(await handler.Handle(new ListarUsuariosQuery(buscar, activo), ct));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> ConsultarUsuario(long id,
        [FromServices] IHandler<ConsultarUsuarioQuery, Ficha> handler,
        CancellationToken ct)
    {
        return Ok(await handler.Handle(new ConsultarUsuarioQuery(id), ct));
    }

    [HttpPut("{id:long}/clave")]
    public async Task<IActionResult> RestablecerClaveUsuario(long id,
        [FromBody] RestablecerClaveUsuarioRequest datos,
        [FromServices] IHandler<RestablecerClaveUsuarioCommand, bool> handler,
        CancellationToken ct)
    {
        await handler.Handle(new RestablecerClaveUsuarioCommand(id, datos.ClaveNueva), ct);
        return NoContent();
    }
}
