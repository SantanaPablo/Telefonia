using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using Telefonia.Application.UseCases.Empleados.Commands.RegistrarEmpleado;
using Telefonia.Application.UseCases.Empleados.Commands.EditarEmpleado;
using Telefonia.Application.UseCases.Empleados.Commands.DesactivarEmpleado;
using Telefonia.Application.UseCases.Empleados.Queries.BuscarEmpleados;
using Telefonia.Application.UseCases.Empleados.Queries.ConsultarEmpleado;
using Telefonia.Application.UseCases.Empleados.Queries.ConsultarLineasEmpleado;

namespace Telefonia.API.Controllers;

[ApiController]
[Authorize]
[Route("api/empleados")]
public sealed class EmpleadosController : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> RegistrarEmpleado(
        [FromBody] DatosEmpleado datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarEmpleadoCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos, clave), ct);
        return StatusCode(201, resultado);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<ActionResult<Confirmacion>> EditarEmpleado(
        long id,
        [FromBody] DatosEmpleado datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<EditarEmpleadoCommand, Confirmacion> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, datos, clave), ct);
        return Ok(resultado);
    }

    [HttpPost("{id:long}/desactivacion")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> DesactivarEmpleado(
        long id,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<DesactivarEmpleadoCommand, Confirmacion> handler, CancellationToken ct)
    {
        await handler.Handle(new(id, clave), ct);
        return NoContent();
    }

    [HttpPost("busqueda")]
    public async Task<ActionResult<Pagina<EmpleadoDto>>> BuscarEmpleados(
        [FromBody] BusquedaEmpleados datos,
        [FromServices] IHandler<BuscarEmpleadosQuery, Pagina<EmpleadoDto>> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(datos), ct);
        return Ok(resultado);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EmpleadoDto>> ConsultarEmpleado(
        long id,
        [FromServices] IHandler<ConsultarEmpleadoQuery, EmpleadoDto> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id), ct);
        return Ok(resultado);
    }

    [HttpGet("{id:long}/lineas")]
    public async Task<ActionResult<Pagina<LineaDto>>> ConsultarLineasEmpleado(
        long id,
        [FromQuery] DateTimeOffset? fecha, [FromQuery] int? pagina, [FromQuery] int? tamano,
        [FromServices] IHandler<ConsultarLineasEmpleadoQuery, Pagina<LineaDto>> handler, CancellationToken ct)
    {
        var resultado = await handler.Handle(new(id, fecha, pagina ?? 1, tamano ?? 25), ct);
        return Ok(resultado);
    }
}
