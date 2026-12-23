namespace Telefonia.Application.UseCases.Dispositivos.Queries.ListarDisponibles;

public sealed class ListarDisponiblesHandler(
    Permisos permisos,
    IInventarioLectura lectura) : IHandler<ListarDisponiblesQuery, PaginaEquipos>
{
    public async Task<PaginaEquipos> Handle(ListarDisponiblesQuery m, CancellationToken ct)
    {
        var actor = await permisos.InventarioAsync(false, ct);
        Disponibilidad.ValidarFiltro(m.Filtro);
        var filtro = m.Filtro with { Estado = EstadoEquipo.Disponible };
        var usos = Disponibilidad.Usos(m.Modalidad);
        var (total, filas) = await lectura.ListarAsync(filtro, usos, ct);
        return new(filtro.Pagina, filtro.Tamano, total, filas.Select(d => Disponibilidad.Ficha(d, actor)).ToList());
    }
}
