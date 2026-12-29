using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Queries.ListarEntregas;

public record ListarEntregasQuery(FiltroEntregas Datos);

public sealed class ListarEntregasHandler(Permisos permisos, IEntregaRepository entregas)
    : IHandler<ListarEntregasQuery, Pagina<EntregaDto>>
{
    public async Task<Pagina<EntregaDto>> Handle(ListarEntregasQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var filtro = ReglasEntrega.Filtro(m.Datos);
        var pagina = await entregas.ListarAsync(filtro, ct);
        var pendientes = await entregas.PendientesAsync(pagina.Elementos.Select(x => x.DispositivoId).ToArray(), ct);
        return pagina.Proyectar(x => ReglasEntrega.Proyectar(x, actor, pendientes.Contains(x.DispositivoId)));
    }
}
