namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class EventoAccesoRepository(AppDbContext db) : IEventoAccesoRepository
{
    public void Agregar(EventoAcceso evento) => db.Add(evento);
}
