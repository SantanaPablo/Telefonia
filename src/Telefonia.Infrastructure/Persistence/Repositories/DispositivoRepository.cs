namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class DispositivoRepository(AppDbContext db) : IDispositivoRepository
{
    public void Agregar(Dispositivo dispositivo) => db.Add(dispositivo);

    public Task<Dispositivo?> ParaActualizarAsync(long id, CancellationToken ct) =>
        db.Set<Dispositivo>().Include(x => x.Asignaciones).ThenInclude(x => x.Empleado)
            .Include(x => x.Usos).ThenInclude(x => x.Linea).AsSplitQuery().Include(x => x.Modelo).ThenInclude(x => x.Marca)
            .Include(x => x.Movimientos).SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<HashSet<string>> OcupadosAsync(string[] imeis, CancellationToken ct)
    {
        var encontrados = new HashSet<string>(StringComparer.Ordinal);
        foreach (var bloque in imeis.Chunk(500))
        {
            var pares = await db.Set<Dispositivo>().AsNoTracking()
                .Where(x => bloque.Contains(x.ImeiPrincipal) || (x.ImeiSecundario != null && bloque.Contains(x.ImeiSecundario)))
                .Select(x => new { x.ImeiPrincipal, x.ImeiSecundario }).ToListAsync(ct);
            foreach (var par in pares)
            {
                encontrados.Add(par.ImeiPrincipal);
                if (par.ImeiSecundario != null) encontrados.Add(par.ImeiSecundario);
            }
        }
        return encontrados;
    }

    public async Task<List<Movimiento>> ReintentoAsync(long usuarioId, string clave, CancellationToken ct)
    {
        var operacion = await db.Set<Movimiento>().AsNoTracking()
            .Where(x => x.UsuarioId == usuarioId && x.ClaveReintento == clave)
            .Select(x => (Guid?)x.OperacionId).SingleOrDefaultAsync(ct);
        if (operacion == null) return [];
        var equipos = await db.Set<Dispositivo>().AsNoTrackingWithIdentityResolution()
            .Include(d => d.Modelo).ThenInclude(m => m.Marca)
            .Include(d => d.Movimientos)
            .Where(d => d.Movimientos.Any(m => m.OperacionId == operacion.Value))
            .ToListAsync(ct);
        return equipos.SelectMany(d => d.Movimientos).Where(m => m.OperacionId == operacion.Value)
            .OrderBy(m => m.Fila).ToList();
    }
}
