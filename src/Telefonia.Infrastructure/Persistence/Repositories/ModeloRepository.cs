namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class ModeloRepository(AppDbContext db) : IModeloRepository
{
    public Task<Modelo?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<Modelo>().Include(x => x.Marca).SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<ModeloDto>> ListarAsync(long? marcaId, CancellationToken ct)
    {
        var consulta = db.Set<Modelo>().AsNoTracking();
        if (marcaId.HasValue) consulta = consulta.Where(x => x.MarcaId == marcaId);
        return consulta.OrderBy(x => x.Marca.Nombre).ThenBy(x => x.Nombre).ThenBy(x => x.Id)
            .Select(x => new ModeloDto(x.Id, x.MarcaId, x.Marca.Nombre, x.Nombre, x.Grupo)).ToListAsync(ct);
    }

    public void Agregar(Modelo modelo) => db.Add(modelo);
}
