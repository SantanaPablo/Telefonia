using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Prestadores.Queries.ListarPrestadores;

public record ListarPrestadoresQuery(int Pagina, int Tamano);

public sealed class ListarPrestadoresHandler(Permisos permisos, IPrestadorRepository prestadores)
    : IHandler<ListarPrestadoresQuery, Pagina<PrestadorDto>>
{
    public async Task<Pagina<PrestadorDto>> Handle(ListarPrestadoresQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        Fichas.ValidarPagina(m.Pagina, m.Tamano);
        return (await prestadores.ListarAsync(m.Pagina, m.Tamano, ct)).Proyectar(Fichas.Prestador);
    }
}
