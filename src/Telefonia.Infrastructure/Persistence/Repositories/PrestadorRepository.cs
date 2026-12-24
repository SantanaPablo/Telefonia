namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class PrestadorRepository(AppDbContext db) : IPrestadorRepository
{
    public void Agregar(Prestador entidad) => db.Add(entidad);

    public Task<Prestador?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<Prestador>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Pagina<Prestador>> ListarAsync(int pagina, int tamano, CancellationToken ct) =>
        db.Set<Prestador>().AsNoTracking().OrderBy(x => x.Nombre).ThenBy(x => x.Id).PaginaAsync(pagina, tamano, ct);
}
