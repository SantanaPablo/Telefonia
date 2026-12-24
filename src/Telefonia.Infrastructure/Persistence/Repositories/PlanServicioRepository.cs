namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class PlanServicioRepository(AppDbContext db) : IPlanServicioRepository
{
    public void Agregar(PlanServicio entidad) => db.Add(entidad);

    public Task<PlanServicio?> BuscarAsync(long id, CancellationToken ct) =>
        db.Set<PlanServicio>().SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Pagina<PlanServicio>> ListarAsync(long? prestadorId, int pagina, int tamano, CancellationToken ct) =>
        db.Set<PlanServicio>().AsNoTracking().Include(x => x.Prestador)
            .Where(x => prestadorId == null || x.PrestadorId == prestadorId)
            .OrderBy(x => x.NombreServicio).ThenBy(x => x.Id).PaginaAsync(pagina, tamano, ct);
}
