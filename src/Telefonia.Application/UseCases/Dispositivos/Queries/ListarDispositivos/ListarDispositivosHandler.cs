namespace Telefonia.Application.UseCases.Dispositivos.Queries.ListarDispositivos;

public sealed class ListarDispositivosHandler(
    Permisos permisos,
    IInventarioLectura lectura) : IHandler<ListarDispositivosQuery, PaginaEquipos>
{
    public async Task<PaginaEquipos> Handle(ListarDispositivosQuery m, CancellationToken ct)
    {
        var actor = await permisos.InventarioAsync(false, ct);
        Disponibilidad.ValidarFiltro(m.Filtro);
        var filtro = m.Filtro;
        var (total, filas) = await lectura.ListarAsync(filtro, null, ct);
        return new(filtro.Pagina, filtro.Tamano, total, filas.Select(d => Disponibilidad.Ficha(d, actor)).ToList());
    }
}
