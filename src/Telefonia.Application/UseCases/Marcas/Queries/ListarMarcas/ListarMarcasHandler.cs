namespace Telefonia.Application.UseCases.Marcas.Queries.ListarMarcas;

public sealed class ListarMarcasHandler(
    Permisos permisos,
    IMarcaRepository repo) : IHandler<ListarMarcasQuery, List<MarcaDto>>
{
    public async Task<List<MarcaDto>> Handle(ListarMarcasQuery m, CancellationToken ct)
    {
        await permisos.InventarioAsync(false, ct);
        return await repo.ListarAsync(ct);
    }
}
