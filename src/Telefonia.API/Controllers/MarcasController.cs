using Telefonia.Application.UseCases.Marcas.Queries.ListarMarcas;
using Telefonia.Application.UseCases.Marcas.Commands.CrearMarca;
using Telefonia.Application.UseCases.Marcas.Commands.ModificarMarca;

namespace Telefonia.API.Controllers;

public sealed record DatosMarca(string Nombre);

[ApiController]
[Authorize]
[Route("api/marcas")]
public sealed class MarcasController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarMarcas(
        [FromServices] IHandler<ListarMarcasQuery, List<MarcaDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(), ct));

    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> CrearMarca([FromBody] DatosMarca datos,
        [FromServices] IHandler<CrearMarcaCommand, MarcaDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos.Nombre), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> ModificarMarca(long id, [FromBody] DatosMarca datos,
        [FromServices] IHandler<ModificarMarcaCommand, MarcaDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos.Nombre), ct);
        return Ok(resultado);
    }
}
