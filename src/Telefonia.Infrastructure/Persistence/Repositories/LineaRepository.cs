namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class LineaRepository(AppDbContext db) : ILineaRepository
{
    public void Agregar(Linea entidad) => db.Add(entidad);

    public Task<bool> ExisteNumeroAsync(string numero, CancellationToken ct) =>
        db.Set<Linea>().AnyAsync(x => x.Numero == numero, ct);

    public Task<bool> TieneAsignacionesAsync(long empleadoId, DateTime fecha, CancellationToken ct) =>
        db.Set<AsignacionLinea>().AnyAsync(x => x.EmpleadoId == empleadoId && (x.Hasta == null || x.Hasta > fecha), ct);

    public Task<Linea?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<Linea>().Include(x => x.Asignaciones).Include(x => x.Planes).Include(x => x.Usos)
            .AsSplitQuery().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Linea?> ConsultarAsync(long id, CancellationToken ct) =>
        db.Set<Linea>().AsNoTracking().Include(x => x.Asignaciones).ThenInclude(x => x.Empleado)
            .Include(x => x.Planes).ThenInclude(x => x.Plan).ThenInclude(x => x.Prestador)
            .Include(x => x.Usos).ThenInclude(x => x.Dispositivo).AsSplitQuery().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Pagina<Linea>> ListarAsync(FiltroLineas filtro, DateTime fecha, CancellationToken ct)
    {
        var q = db.Set<Linea>().AsNoTracking();
        if (filtro.Asignada == false) q = q.Where(x => x.TransferidaUtc == null || x.TransferidaUtc > fecha);
        if (filtro.Numero is not null) q = q.Where(x => x.Numero.Contains(filtro.Numero));
        if (filtro.Estado.HasValue) q = q.Where(x => x.EstadoServicio == (byte)filtro.Estado.Value);
        if (filtro.EmpleadoId.HasValue)
            q = q.Where(x => x.Asignaciones.Any(y => y.EmpleadoId == filtro.EmpleadoId &&
                y.Desde <= fecha && (y.Hasta == null || y.Hasta > fecha)));
        if (filtro.Asignada.HasValue)
            q = q.Where(x => x.Asignaciones.Any(y => y.Desde <= fecha && (y.Hasta == null || y.Hasta > fecha)) == filtro.Asignada);
        return q.Include(x => x.Asignaciones.Where(y => y.Desde <= fecha && (y.Hasta == null || y.Hasta > fecha)))
                .ThenInclude(x => x.Empleado)
            .Include(x => x.Planes.Where(y => y.Desde <= fecha && (y.Hasta == null || y.Hasta > fecha)))
                .ThenInclude(x => x.Plan).ThenInclude(x => x.Prestador)
            .Include(x => x.Usos.Where(y => y.Desde <= fecha && (y.Hasta == null || y.Hasta > fecha)))
                .ThenInclude(x => x.Dispositivo)
            .AsSingleQuery().OrderBy(x => x.Numero).PaginaAsync(filtro.Pagina, filtro.Tamano, ct);
    }
}
