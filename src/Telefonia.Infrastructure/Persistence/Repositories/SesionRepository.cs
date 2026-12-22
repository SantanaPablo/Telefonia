namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class SesionRepository(AppDbContext db) : ISesionRepository
{
    public void Agregar(Sesion sesion) => db.Add(sesion);
    public Task<Sesion?> BuscarAsync(Guid id, CancellationToken ct) =>
        db.Set<Sesion>().Include(x => x.Usuario).ThenInclude(x => x.Rol).SingleOrDefaultAsync(x => x.Id == id, ct);
    public async Task RevocarAsync(long usuarioId, CancellationToken ct)
    {
        var abiertas = await db.Set<Sesion>().Where(x => x.UsuarioId == usuarioId && !x.Revocada).ToListAsync(ct);
        foreach (var sesion in abiertas) sesion.Revocada = true;
    }
}
