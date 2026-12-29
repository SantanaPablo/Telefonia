using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.Devoluciones.Queries.ListarDevoluciones;

public record ListarDevolucionesQuery(FiltroResoluciones Datos);

public sealed class ListarDevolucionesHandler(Permisos permisos, IDevolucionRepository devoluciones)
    : IHandler<ListarDevolucionesQuery, Pagina<DevolucionDto>>
{
    public async Task<Pagina<DevolucionDto>> Handle(ListarDevolucionesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var f = m.Datos;
        Fichas.ValidarPagina(f.Pagina, f.Tamano);
        var gestion = Permisos.PuedeGestionar(actor);
        var filas = await devoluciones.ConsultarAsync(f.OperacionId, f.DispositivoId, f.Sd, ct);
        return Paginar(filas.Select(x => new DevolucionDto(x.Id, x.OperacionId, x.DispositivoId, x.AsignacionId,
            Utc(x.Fecha), x.Sd, x.Motivo, (DestinoDevolucion)x.Destino, (CondicionStock)x.CondicionStock,
            x.CondicionFisica, (UsoEquipo?)x.UsoPermitido, gestion ? x.Observaciones : null)), f);
    }
}
