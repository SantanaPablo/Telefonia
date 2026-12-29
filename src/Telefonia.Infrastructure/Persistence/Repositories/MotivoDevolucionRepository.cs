namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class MotivoDevolucionRepository(AppDbContext db) : IMotivoDevolucionRepository
{
    public void Agregar(MotivoDevolucion motivo) =>
        db.Add(motivo);

    public Task<MotivoDevolucion?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<MotivoDevolucion>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<MotivoDevolucion>> ListarAsync(CancellationToken ct) =>
        db.Set<MotivoDevolucion>().AsNoTracking().OrderBy(x => x.Nombre).ThenBy(x => x.Id).ToListAsync(ct);
}
