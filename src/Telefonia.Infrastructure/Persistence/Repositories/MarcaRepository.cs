namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class MarcaRepository(AppDbContext db) : IMarcaRepository
{
    public Task<Marca?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<Marca>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<MarcaDto>> ListarAsync(CancellationToken ct) =>
        db.Set<Marca>().AsNoTracking().OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Select(x => new MarcaDto(x.Id, x.Nombre)).ToListAsync(ct);

    public void Agregar(Marca marca) => db.Add(marca);
}
