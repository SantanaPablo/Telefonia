using Telefonia.Application.UseCases.Dispositivos.Queries.ListarDisponibles;
using Telefonia.Application.UseCases.Dispositivos.Queries.ListarDispositivos;
using Telefonia.Application.UseCases.Dispositivos.Queries.ObtenerDispositivoPorImei;
using Telefonia.Application.UseCases.Dispositivos.Queries.ConsultarDispositivo;
using Telefonia.Application.UseCases.Dispositivos.Queries.RevisarAltaDispositivos;
using Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivos;
using Telefonia.Application.UseCases.Dispositivos.Commands.HabilitarDispositivo;
using Telefonia.Application.UseCases.Dispositivos.Commands.ActualizarObservaciones;
using Telefonia.Application.UseCases.Dispositivos.Queries.ConsultarOpcionesAlta;
using Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivo;

namespace Telefonia.API.Controllers;

[ApiController]
[Route("api/dispositivos")]
[Authorize]
public sealed class DispositivosController : ControllerBase
{
    [HttpGet("opciones")]
    public async Task<IActionResult> Opciones([FromServices] IHandler<ConsultarOpcionesAltaQuery, OpcionesAlta> handler,
        CancellationToken ct) => Ok(await handler.Handle(new(), ct));

    [HttpPost]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> Registrar([FromBody] AltaRequest datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarDispositivoCommand, ResultadoEquipo> handler, CancellationToken ct)
    {
        var alta = await handler.Handle(new(datos.Mapear(), clave), ct);
        return CreatedAtAction(nameof(Consultar), new { id = alta.Ficha.DispositivoId }, alta);
    }

    [HttpPost("lotes/revision")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> Revisar([FromBody] LoteRequest datos,
        [FromServices] IHandler<RevisarAltaDispositivosQuery, RevisionLote> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos.Mapear()), ct));

    [HttpPost("lotes")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> Confirmar([FromBody] ConfirmarLoteRequest datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<RegistrarDispositivosCommand, ResultadoLote> handler, CancellationToken ct) =>
        StatusCode(201, await handler.Handle(new(datos.Lote.Mapear(), datos.Cantidad, clave), ct));

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroInventario filtro,
        [FromServices] IHandler<ListarDispositivosQuery, PaginaEquipos> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(filtro), ct));

    [HttpGet("disponibles")]
    public async Task<IActionResult> Disponibles([FromQuery] FiltroInventario filtro, [FromQuery] Modalidad? modalidad,
        [FromServices] IHandler<ListarDisponiblesQuery, PaginaEquipos> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(filtro, modalidad), ct));

    [HttpPost("busqueda-imei")]
    public async Task<IActionResult> Buscar([FromBody] BuscarImeiRequest datos,
        [FromServices] IHandler<ObtenerDispositivoPorImeiQuery, FichaEquipo> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(datos.Imei), ct));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Consultar(long id,
        [FromServices] IHandler<ConsultarDispositivoQuery, FichaEquipo> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id), ct));

    [HttpPost("{id:long}/habilitacion")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> Habilitar(long id, [FromBody] HabilitacionRequest datos,
        [FromHeader(Name = "Idempotency-Key")] string? clave,
        [FromServices] IHandler<HabilitarDispositivoCommand, ResultadoEquipo> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id, datos.Version, datos.UsoPermitido, datos.Motivo, clave), ct));

    [HttpPatch("{id:long}/observaciones")]
    [Authorize(Roles = Permisos.Gestion)]
    public async Task<IActionResult> EditarObservaciones(long id, [FromBody] ObservacionesRequest datos,
        [FromServices] IHandler<ActualizarObservacionesCommand, FichaEquipo> handler, CancellationToken ct) =>
        Ok(await handler.Handle(new(id, datos.Version, datos.Observaciones, datos.Motivo), ct));
}
