namespace Telefonia.Infrastructure.Persistence.Repositories;

internal static class Paginacion
{
    public static async Task<Pagina<T>> PaginaAsync<T>(this IOrderedQueryable<T> consulta, int pagina, int tamano, CancellationToken ct) =>
        new(pagina, tamano, await consulta.CountAsync(ct),
            await consulta.Skip((pagina - 1) * tamano).Take(tamano).ToListAsync(ct));
}
