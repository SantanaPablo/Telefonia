using Telefonia.Application.UseCases.Modelos.Queries.ListarModelos;
using Telefonia.Application.UseCases.Modelos.Commands.CrearModelo;
using Telefonia.Application.UseCases.Modelos.Commands.ModificarModelo;

namespace Telefonia.API.Controllers;

public sealed record DatosModelo(long MarcaId, string Nombre, string Grupo);

[ApiController]
[Authorize]
[Route("api/modelos")]
public sealed class ModelosController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListarModelos(long? marcaId,
        [FromServices] IHandler<ListarModelosQuery, List<ModeloDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(marcaId), ct));

    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> CrearModelo([FromBody] DatosModelo datos,
        [FromServices] IHandler<CrearModeloCommand, ModeloDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos.MarcaId, datos.Nombre, datos.Grupo), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> ModificarModelo(long id, [FromBody] DatosModelo datos,
        [FromServices] IHandler<ModificarModeloCommand, ModeloDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos.MarcaId, datos.Nombre, datos.Grupo), ct);
        return Ok(resultado);
    }
}
