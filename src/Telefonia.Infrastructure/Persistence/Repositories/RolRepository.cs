namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class RolRepository(AppDbContext db) : IRolRepository
{
    public Task<Rol?> BuscarAsync(string nombre, CancellationToken ct) =>
        db.Set<Rol>().SingleOrDefaultAsync(x => x.Nombre == nombre, ct);
}
