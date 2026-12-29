using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.Devoluciones.Queries.ListarDevolucionesPendientes;

public record ListarDevolucionesPendientesQuery(FiltroEntregas Datos);

public sealed class ListarDevolucionesPendientesHandler(Permisos permisos, IEntregaRepository entregas)
    : IHandler<ListarDevolucionesPendientesQuery, Pagina<EntregaDto>>
{
    public async Task<Pagina<EntregaDto>> Handle(ListarDevolucionesPendientesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var filtro = Rules.Entregas.ReglasEntrega.Filtro(m.Datos) with { Pendientes = true, SoloDevoluciones = true };
        var pagina = await entregas.ListarAsync(filtro, ct);
        return pagina.Proyectar(x => Rules.Entregas.ReglasEntrega.Proyectar(x, actor, true));
    }
}
