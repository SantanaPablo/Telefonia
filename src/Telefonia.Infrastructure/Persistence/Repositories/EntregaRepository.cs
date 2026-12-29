namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class EntregaRepository(AppDbContext db) : IEntregaRepository
{
    private IQueryable<AsignacionDispositivo> PorDevolver => db.Set<AsignacionDispositivo>()
        .Where(x => x.Hasta == null && (!x.Empleado.Activo ||
            db.Set<Entrega>().Any(y => y.AsignacionAnteriorId == x.Id && y.FechaRecepcion != null)));

    public Task<HashSet<long>> PendientesAsync(long[] ids, CancellationToken ct) =>
        ids.Length == 0 ? Task.FromResult(new HashSet<long>()) :
        PorDevolver.Where(x => ids.Contains(x.DispositivoId)).Select(x => x.DispositivoId).ToHashSetAsync(ct);

    public void Agregar(Entrega entrega) => db.Add(entrega);

    public Task<Dispositivo?> EquipoAsync(long? id, string? imei, CancellationToken ct) =>
        db.Set<Dispositivo>().Include(x => x.Modelo).ThenInclude(x => x.Marca)
            .Include(x => x.Asignaciones).ThenInclude(x => x.Empleado)
            .Include(x => x.Usos).ThenInclude(x => x.Linea).ThenInclude(x => x.Asignaciones)
            .Include(x => x.Movimientos).AsSplitQuery()
            .SingleOrDefaultAsync(x => id != null ? x.Id == id : x.ImeiPrincipal == imei || x.ImeiSecundario == imei, ct);

    public Task<Entrega?> ParaRecibirAsync(long id, CancellationToken ct) =>
        db.Set<Entrega>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Entrega>> OperacionAsync(Guid operacion, CancellationToken ct) =>
        db.Set<Entrega>().AsNoTracking().Where(x => x.OperacionId == operacion).OrderBy(x => x.Fila).ToListAsync(ct);

    public Task<bool> TieneRecambioAsync(long asignacionId, CancellationToken ct) =>
        db.Set<Entrega>().AnyAsync(x => x.AsignacionAnteriorId == asignacionId, ct);

    private IQueryable<Entrega> Lectura => db.Set<Entrega>().AsNoTracking()
        .Include(x => x.Empleado).Include(x => x.Receptor).Include(x => x.Dispositivo)
        .Include(x => x.Anterior).Include(x => x.Linea).Include(x => x.Asignacion);

    public Task<Entrega?> DetalleAsync(long id, CancellationToken ct) =>
        Lectura.SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<AsignacionDispositivo>> HistorialAsync(long empleadoId, CancellationToken ct) =>
        db.Set<AsignacionDispositivo>().AsNoTracking().Include(x => x.Dispositivo).Include(x => x.Entrega)
            .Where(x => x.EmpleadoId == empleadoId).OrderByDescending(x => x.Desde).ThenByDescending(x => x.Id).ToListAsync(ct);

    public Task<Pagina<Entrega>> ListarAsync(FiltroEntregas f, CancellationToken ct)
    {
        var q = Lectura;
        if (f.Sd != null) q = q.Where(x => x.Sd == f.Sd);
        if (f.Legajo != null) q = q.Where(x => x.Empleado.Legajo == f.Legajo);
        if (f.EmpleadoId.HasValue) q = q.Where(x => x.EmpleadoId == f.EmpleadoId);
        if (f.Numero != null) q = q.Where(x => x.Linea != null && x.Linea.Numero == f.Numero);
        if (f.DispositivoId.HasValue) q = q.Where(x => x.DispositivoId == f.DispositivoId || x.AnteriorId == f.DispositivoId);
        if (f.Imei != null) q = q.Where(x => x.Dispositivo.ImeiPrincipal == f.Imei || x.Dispositivo.ImeiSecundario == f.Imei ||
            (x.Anterior != null && (x.Anterior.ImeiPrincipal == f.Imei || x.Anterior.ImeiSecundario == f.Imei)));
        if (f.Medio.HasValue) q = q.Where(x => x.Medio == (byte)f.Medio.Value);
        if (f.Desde is { } desde) q = q.Where(x => x.FechaSalida >= desde.UtcDateTime);
        if (f.Hasta is { } hasta) q = q.Where(x => x.FechaSalida < hasta.UtcDateTime);
        if (f.Pendientes) q = q.Where(x => (!f.SoloDevoluciones && x.FechaRecepcion == null) ||
            PorDevolver.Any(y => y.EntregaId == x.Id));
        return q.OrderByDescending(x => x.FechaSalida).ThenByDescending(x => x.Id).PaginaAsync(f.Pagina, f.Tamano, ct);
    }
}
