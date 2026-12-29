using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.Incidentes.Queries.ListarIncidentes;

public record ListarIncidentesQuery(FiltroResoluciones Datos);

public sealed class ListarIncidentesHandler(Permisos permisos, IIncidenteRepository incidentes)
    : IHandler<ListarIncidentesQuery, Pagina<IncidenteDto>>
{
    public async Task<Pagina<IncidenteDto>> Handle(ListarIncidentesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var f = m.Datos;
        Fichas.ValidarPagina(f.Pagina, f.Tamano);
        var gestion = Permisos.PuedeGestionar(actor);
        var filas = await incidentes.ConsultarAsync(f.OperacionId, f.DispositivoId, f.Sd, ct);
        return Paginar(filas.Select(x => new IncidenteDto(x.Id, x.OperacionId, x.DispositivoId, x.AsignacionId,
            (TipoIncidente)x.Tipo, Utc(x.Fecha), Opcional(x.FechaIncidente), x.Sd, gestion ? x.Observaciones : null,
            Opcional(x.FechaRecuperacion), x.SdRecuperacion, gestion ? x.ObservacionesRecuperacion : null)), f);
    }
}
