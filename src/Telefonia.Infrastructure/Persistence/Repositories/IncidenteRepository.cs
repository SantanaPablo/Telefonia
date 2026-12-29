namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class IncidenteRepository(AppDbContext db) : IIncidenteRepository
{
    public void Agregar(IncidenteDispositivo registro) =>
        db.Add(registro);

    public Task<IncidenteDispositivo?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<IncidenteDispositivo>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<IncidenteDispositivo>> ConsultarAsync(Guid? operacion, long? dispositivo, string? sd, CancellationToken ct) =>
        db.Set<IncidenteDispositivo>().AsNoTracking().Where(x => (operacion == null || x.OperacionId == operacion || x.OperacionRecuperacionId == operacion)
            && (dispositivo == null || x.DispositivoId == dispositivo) && (sd == null || x.Sd == sd || x.SdRecuperacion == sd))
            .OrderByDescending(x => x.Fecha).ThenBy(x => x.Id).ToListAsync(ct);
}
