using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Planes.Queries.ListarPlanes;

public record ListarPlanesQuery(long? PrestadorId, int Pagina, int Tamano);

public sealed class ListarPlanesHandler(Permisos permisos, IPlanServicioRepository planes)
    : IHandler<ListarPlanesQuery, Pagina<PlanDto>>
{
    public async Task<Pagina<PlanDto>> Handle(ListarPlanesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        Fichas.ValidarPagina(m.Pagina, m.Tamano);
        return (await planes.ListarAsync(m.PrestadorId, m.Pagina, m.Tamano, ct)).Proyectar(Fichas.Plan);
    }
}
