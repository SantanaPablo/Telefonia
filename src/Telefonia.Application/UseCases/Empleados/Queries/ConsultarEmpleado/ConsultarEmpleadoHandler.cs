using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Queries.ConsultarEmpleado;

public record ConsultarEmpleadoQuery(long Id);

public sealed class ConsultarEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados, IEntregaRepository entregas)
    : IHandler<ConsultarEmpleadoQuery, EmpleadoDto>
{
    public async Task<EmpleadoDto> Handle(ConsultarEmpleadoQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var empleado = await empleados.BuscarAsync(m.Id, ct) ?? throw Falta("el empleado");
        var historial = await empleados.HistorialAsync(m.Id, ct);
        var equipos = await entregas.HistorialAsync(m.Id, ct);
        var pendientes = await entregas.PendientesAsync(equipos.Select(x => x.DispositivoId).ToArray(), ct);
        return Fichas.Empleado(empleado, actor) with
        {
            Asignaciones = historial.Select(Fichas.Asignacion).ToList(),
            Equipos = equipos.Select(x => new Rules.Entregas.EquipoEmpleado(x.Id, x.EntregaId, x.DispositivoId,
                x.Dispositivo.ImeiPrincipal, (Modalidad)x.Modalidad, DateTime.SpecifyKind(x.Desde, DateTimeKind.Utc),
                x.Hasta.HasValue ? DateTime.SpecifyKind(x.Hasta.Value, DateTimeKind.Utc) : null,
                x.Hasta == null && pendientes.Contains(x.DispositivoId))).ToList()
        };
    }
}
