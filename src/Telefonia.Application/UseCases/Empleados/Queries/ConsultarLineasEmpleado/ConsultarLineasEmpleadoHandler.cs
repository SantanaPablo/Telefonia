using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Queries.ConsultarLineasEmpleado;

public record ConsultarLineasEmpleadoQuery(long Id, DateTimeOffset? Fecha, int Pagina, int Tamano);

public sealed class ConsultarLineasEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados, ILineaRepository lineas, TimeProvider reloj)
    : IHandler<ConsultarLineasEmpleadoQuery, Pagina<LineaDto>>
{
    public async Task<Pagina<LineaDto>> Handle(ConsultarLineasEmpleadoQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        Fichas.ValidarPagina(m.Pagina, m.Tamano);
        if (await empleados.BuscarAsync(m.Id, ct) == null) throw Falta("el empleado");
        var fecha = Instante(m.Fecha ?? reloj.GetUtcNow());
        var filtro = new FiltroLineas(m.Pagina, m.Tamano, EmpleadoId: m.Id);
        return (await lineas.ListarAsync(filtro, fecha, ct)).Proyectar(x => Fichas.Linea(x, actor, fecha));
    }
}
