using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Queries.ConsultarEmpleado;

public record ConsultarEmpleadoQuery(long Id);

public sealed class ConsultarEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados)
    : IHandler<ConsultarEmpleadoQuery, EmpleadoDto>
{
    public async Task<EmpleadoDto> Handle(ConsultarEmpleadoQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var empleado = await empleados.BuscarAsync(m.Id, ct) ?? throw Falta("el empleado");
        var historial = await empleados.HistorialAsync(m.Id, ct);
        return Fichas.Empleado(empleado, actor) with { Asignaciones = historial.Select(Fichas.Asignacion).ToList() };
    }
}
