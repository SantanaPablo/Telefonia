using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Queries.BuscarEmpleados;

public record BuscarEmpleadosQuery(BusquedaEmpleados Datos);

public sealed class BuscarEmpleadosHandler(Permisos permisos, IEmpleadoRepository empleados)
    : IHandler<BuscarEmpleadosQuery, Pagina<EmpleadoDto>>
{
    public async Task<Pagina<EmpleadoDto>> Handle(BuscarEmpleadosQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var d = m.Datos;
        Fichas.ValidarPagina(d.Pagina, d.Tamano);
        return (await empleados.BuscarAsync(d.Texto?.Trim() ?? "", d.Activo, d.Pagina, d.Tamano, ct))
            .Proyectar(x => Fichas.Empleado(x, actor));
    }
}
