namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class AuditoriaRepository(AppDbContext db) : IAuditoriaRepository
{
    public void Agregar(Auditoria cambio) => db.Add(cambio);
    public Task<Auditoria?> ReintentoAsync(long usuarioId, string clave, CancellationToken ct) =>
        db.Set<Auditoria>().AsNoTracking().Include(x => x.Linea).Include(x => x.Detalles)
            .SingleOrDefaultAsync(x => x.UsuarioId == usuarioId && x.ClaveReintento == clave, ct);
}
