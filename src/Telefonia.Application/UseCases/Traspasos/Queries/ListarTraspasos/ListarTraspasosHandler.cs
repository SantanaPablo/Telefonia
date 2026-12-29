using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.Traspasos.Queries.ListarTraspasos;

public record ListarTraspasosQuery(FiltroResoluciones Datos);

public sealed class ListarTraspasosHandler(Permisos permisos, ITraspasoRepository traspasos)
    : IHandler<ListarTraspasosQuery, Pagina<TraspasoDto>>
{
    public async Task<Pagina<TraspasoDto>> Handle(ListarTraspasosQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var f = m.Datos;
        Fichas.ValidarPagina(f.Pagina, f.Tamano);
        var gestion = Permisos.PuedeGestionar(actor);
        var filas = new List<TraspasoDto>();
        if (f.LineaId == null)
            foreach (var x in await traspasos.DispositivosAsync(f.OperacionId, f.DispositivoId, f.Sd, ct))
                filas.Add(new(x.Id, x.OperacionId, x.DispositivoId, null, x.AsignacionId, Utc(x.Fecha), x.Sd,
                    x.PropietarioAnterior, gestion ? x.DestinatarioId : null, gestion ? x.DestinatarioExterno : null,
                    gestion ? x.Observaciones : null));
        if (f.DispositivoId == null)
            foreach (var x in await traspasos.LineasAsync(f.OperacionId, f.LineaId, f.Sd, ct))
                filas.Add(new(x.Id, x.OperacionId, null, x.LineaId, x.AsignacionId, Utc(x.Fecha), x.Sd, null,
                    gestion ? x.DestinatarioId : null, gestion ? x.DestinatarioExterno : null, gestion ? x.Observaciones : null));
        return Paginar(filas.OrderByDescending(x => x.Fecha).ThenBy(x => x.Id), f);
    }
}
