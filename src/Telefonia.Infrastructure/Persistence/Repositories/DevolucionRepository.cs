namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class DevolucionRepository(AppDbContext db) : IDevolucionRepository
{
    public void Agregar(Devolucion registro) =>
        db.Add(registro);

    public Task<List<Devolucion>> ConsultarAsync(Guid? operacion, long? dispositivo, string? sd, CancellationToken ct) =>
        db.Set<Devolucion>().AsNoTracking().Where(x => (operacion == null || x.OperacionId == operacion)
            && (dispositivo == null || x.DispositivoId == dispositivo) && (sd == null || x.Sd == sd))
            .OrderByDescending(x => x.Fecha).ThenBy(x => x.Id).ToListAsync(ct);
}
