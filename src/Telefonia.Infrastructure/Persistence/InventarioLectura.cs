namespace Telefonia.Infrastructure.Persistence;

internal sealed class InventarioLectura(AppDbContext db) : IInventarioLectura
{
    private IQueryable<Dispositivo> Fichas => db.Set<Dispositivo>().AsNoTracking()
        .Include(x => x.Asignaciones.Where(y => y.Hasta == null)).ThenInclude(x => x.Empleado)
        .Include(x => x.Usos.Where(y => y.Hasta == null)).ThenInclude(x => x.Linea)
        .AsSplitQuery().Include(x => x.Modelo).ThenInclude(x => x.Marca)
        .Include(x => x.Movimientos.OrderByDescending(m => m.FechaUtc).ThenByDescending(m => m.Id).Take(1));

    public Task<Dispositivo?> BuscarAsync(long? id, string? imei, CancellationToken ct) =>
        id.HasValue ? Fichas.SingleOrDefaultAsync(x => x.Id == id, ct)
            : Fichas.SingleOrDefaultAsync(x => x.ImeiPrincipal == imei || x.ImeiSecundario == imei, ct);

    public async Task<(int Total, List<Dispositivo> Filas)> ListarAsync(FiltroInventario filtro,
        byte[]? usosDisponibles, CancellationToken ct)
    {
        var q = Fichas;
        if (filtro.Imei is string imei) q = q.Where(x => x.ImeiPrincipal == imei || x.ImeiSecundario == imei);
        if (filtro.ModeloId is long modelo) q = q.Where(x => x.ModeloId == modelo);
        if (filtro.MarcaId is long marca) q = q.Where(x => x.Modelo.MarcaId == marca);
        if (filtro.Grupo is string grupo) q = q.Where(x => x.Modelo.Grupo == grupo);
        if (filtro.Propietario is { } propietario) q = q.Where(x => propietario == "Particular"
            ? x.EstadoOperativo == (byte)EstadoEquipo.Transferido
            : x.EstadoOperativo != (byte)EstadoEquipo.Transferido && x.Propietario == propietario);
        if (filtro.CondicionStock is { } stock) q = q.Where(x => x.CondicionStock == (byte)stock);
        if (filtro.Estado is { } estado) q = q.Where(x => x.EstadoOperativo == (byte)estado);
        if (filtro.UsoPermitido is { } uso) q = q.Where(x => x.UsoPermitido == (byte)uso);
        if (usosDisponibles != null)
        {
            // El proveedor trata byte[] como un parámetro binario en lugar de una lista SQL.
            var usos = Array.ConvertAll(usosDisponibles, u => (int)u);
            q = q.Where(x => x.UsoPermitido.HasValue && usos.Contains((int)x.UsoPermitido.Value));
        }
        var total = await q.CountAsync(ct);
        var filas = await q.OrderBy(x => x.Id).Skip((filtro.Pagina - 1) * filtro.Tamano)
            .Take(filtro.Tamano).ToListAsync(ct);
        return (total, filas);
    }

    public Task<List<Movimiento>> HistorialAsync(long id, CancellationToken ct) =>
        db.Set<Movimiento>().AsNoTrackingWithIdentityResolution().AsSplitQuery()
            .Include(x => x.Dispositivo).ThenInclude(x => x.Asignaciones)
            .Include(x => x.Dispositivo).ThenInclude(x => x.Usos).ThenInclude(x => x.Linea)
            .Include(x => x.Entrega).ThenInclude(x => x!.Linea).Where(x => x.DispositivoId == id)
            .OrderBy(x => x.FechaUtc).ThenBy(x => x.Id).ToListAsync(ct);
}
