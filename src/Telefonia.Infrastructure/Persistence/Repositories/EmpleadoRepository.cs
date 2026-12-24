namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class EmpleadoRepository(AppDbContext db) : IEmpleadoRepository
{
    public void Agregar(Empleado entidad) => db.Add(entidad);

    public Task<List<LineaEmpleado>> HistorialAsync(long empleadoId, CancellationToken ct) =>
        db.Set<Linea>().SelectMany(l => l.Asignaciones.Where(x => x.EmpleadoId == empleadoId),
                (l, x) => new { l.Numero, x.LineaId, x.Id, x.Desde, x.Hasta })
            .OrderByDescending(x => x.Desde).ThenByDescending(x => x.Id)
            .Select(x => new LineaEmpleado(x.LineaId, x.Numero, x.Id, x.Desde, x.Hasta)).ToListAsync(ct);

    public Task<Empleado?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<Empleado>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExisteLegajoAsync(string legajo, long excepto, CancellationToken ct) =>
        db.Set<Empleado>().AnyAsync(x => x.Legajo == legajo && x.Id != excepto, ct);

    public async Task<Pagina<Empleado>> BuscarAsync(string texto, bool? activo, int pagina, int tamano, CancellationToken ct)
    {
        var q = db.Set<Empleado>().AsNoTracking();
        if (activo.HasValue) q = q.Where(x => x.Activo == activo);
        if (texto != "") q = q.Where(x => x.Legajo.Contains(texto) || (x.Nombre + " " + x.Apellido).Contains(texto));
        return await q.OrderBy(x => x.Legajo).PaginaAsync(pagina, tamano, ct);
    }
}
