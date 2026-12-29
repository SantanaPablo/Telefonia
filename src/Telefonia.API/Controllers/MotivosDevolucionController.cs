using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.MotivosDevolucion.Commands.RegistrarMotivoDevolucion;
using Telefonia.Application.UseCases.MotivosDevolucion.Commands.EditarMotivoDevolucion;
using Telefonia.Application.UseCases.MotivosDevolucion.Queries.ListarMotivosDevolucion;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/motivos-devolucion")]
public sealed class MotivosDevolucionController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> RegistrarMotivoDevolucion(
        [FromBody] DatosMotivo datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarMotivoDevolucionCommand, Confirmacion> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos, clave), ct));

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> EditarMotivoDevolucion(
        long id,
        [FromBody] DatosMotivo datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<EditarMotivoDevolucionCommand, Confirmacion> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id, datos, clave), ct));

    [HttpGet]
    public async Task<ActionResult<List<MotivoDto>>> ListarMotivosDevolucion(
        [FromServices] IHandler<ListarMotivosDevolucionQuery, List<MotivoDto>> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(), ct));
}
