using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Prestadores.Commands.RegistrarPrestador;
using Telefonia.Application.UseCases.Prestadores.Commands.EditarPrestador;
using Telefonia.Application.UseCases.Prestadores.Queries.ListarPrestadores;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/prestadores")]
public sealed class PrestadoresController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> RegistrarPrestador(
        [FromBody] DatosPrestador datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarPrestadorCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos, clave), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> EditarPrestador(
        long id,
        [FromBody] DatosPrestador datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<EditarPrestadorCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpGet]
    public async Task<ActionResult<Pagina<PrestadorDto>>> ListarPrestadores(
        [FromQuery] int? pagina, [FromQuery] int? tamano,
        [FromServices] IHandler<ListarPrestadoresQuery, Pagina<PrestadorDto>> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(pagina ?? 1, tamano ?? 25), ct);
        return Ok(resultado);
    }
}
