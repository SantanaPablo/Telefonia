using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;

namespace Telefonia.Application.UseCases.Historial.Queries.BuscarGestiones;

public record BuscarGestionesQuery(FiltroEntregas Datos);

public sealed class BuscarGestionesHandler(Permisos permisos, IEntregaRepository entregas)
    : IHandler<BuscarGestionesQuery, Pagina<EntregaDto>>
{
    public async Task<Pagina<EntregaDto>> Handle(BuscarGestionesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var filtro = ReglasEntrega.Filtro(m.Datos);
        var pagina = await entregas.ListarAsync(filtro, ct);
        var pendientes = await entregas.PendientesAsync(pagina.Elementos.Select(x => x.DispositivoId).ToArray(), ct);
        return pagina.Proyectar(x => ReglasEntrega.Proyectar(x, actor, pendientes.Contains(x.DispositivoId)));
    }
}
