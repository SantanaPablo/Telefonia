namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class TraspasoRepository(AppDbContext db) : ITraspasoRepository
{
    public void Agregar(TraspasoDispositivo registro) =>
        db.Add(registro);

    public void Agregar(TraspasoLinea registro) =>
        db.Add(registro);

    public Task<List<TraspasoDispositivo>> DispositivosAsync(Guid? operacion, long? id, string? sd, CancellationToken ct) =>
        db.Set<TraspasoDispositivo>().AsNoTracking().Where(x => (operacion == null || x.OperacionId == operacion)
            && (id == null || x.DispositivoId == id) && (sd == null || x.Sd == sd))
            .OrderByDescending(x => x.Fecha).ThenBy(x => x.Id).ToListAsync(ct);

    public Task<List<TraspasoLinea>> LineasAsync(Guid? operacion, long? id, string? sd, CancellationToken ct) =>
        db.Set<TraspasoLinea>().AsNoTracking().Where(x => (operacion == null || x.OperacionId == operacion)
            && (id == null || x.LineaId == id) && (sd == null || x.Sd == sd))
            .OrderByDescending(x => x.Fecha).ThenBy(x => x.Id).ToListAsync(ct);
}
