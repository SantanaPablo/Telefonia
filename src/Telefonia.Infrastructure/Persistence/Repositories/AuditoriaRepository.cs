namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class AuditoriaRepository(AppDbContext db) : IAuditoriaRepository
{
    public void Agregar(Auditoria cambio) => db.Add(cambio);
}
