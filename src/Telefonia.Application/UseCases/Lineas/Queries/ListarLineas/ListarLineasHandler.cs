using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Queries.ListarLineas;

public record ListarLineasQuery(FiltroLineas Datos);

public sealed class ListarLineasHandler(Permisos permisos, ILineaRepository lineas, TimeProvider reloj)
    : IHandler<ListarLineasQuery, Pagina<LineaDto>>
{
    public async Task<Pagina<LineaDto>> Handle(ListarLineasQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        Fichas.ValidarPagina(m.Datos.Pagina, m.Datos.Tamano);
        if (m.Datos.Estado.HasValue) ValidarEstado(m.Datos.Estado.Value);
        var fecha = Instante(m.Datos.Fecha ?? reloj.GetUtcNow());
        return (await lineas.ListarAsync(m.Datos, fecha, ct)).Proyectar(x => Fichas.Linea(x, actor, fecha));
    }
}
