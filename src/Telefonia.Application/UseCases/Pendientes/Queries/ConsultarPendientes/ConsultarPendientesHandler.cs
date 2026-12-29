using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;

namespace Telefonia.Application.UseCases.Pendientes.Queries.ConsultarPendientes;

public record ConsultarPendientesQuery(FiltroEntregas Datos);

public sealed class ConsultarPendientesHandler(Permisos permisos, IEntregaRepository entregas)
    : IHandler<ConsultarPendientesQuery, Pagina<EntregaDto>>
{
    public async Task<Pagina<EntregaDto>> Handle(ConsultarPendientesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var filtro = ReglasEntrega.Filtro(m.Datos) with { Pendientes = true };
        var pagina = await entregas.ListarAsync(filtro, ct);
        var pendientes = await entregas.PendientesAsync(pagina.Elementos.Select(x => x.DispositivoId).ToArray(), ct);
        return pagina.Proyectar(x => ReglasEntrega.Proyectar(x, actor, pendientes.Contains(x.DispositivoId)));
    }
}
