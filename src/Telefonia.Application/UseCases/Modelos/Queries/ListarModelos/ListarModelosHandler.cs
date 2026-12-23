namespace Telefonia.Application.UseCases.Modelos.Queries.ListarModelos;

public sealed class ListarModelosHandler(
    Permisos permisos,
    IModeloRepository repo) : IHandler<ListarModelosQuery, List<ModeloDto>>
{
    public async Task<List<ModeloDto>> Handle(ListarModelosQuery m, CancellationToken ct)
    {
        await permisos.InventarioAsync(false, ct);
        return await repo.ListarAsync(m.MarcaId, ct);
    }
}
