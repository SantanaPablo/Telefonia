namespace Telefonia.Application.UseCases.Usuarios.Queries.ListarUsuarios;

public sealed class ListarUsuariosHandler(
    Permisos permisos,
    IConsultas lectura) : IHandler<ListarUsuariosQuery, List<Ficha>>
{
    public async Task<List<Ficha>> Handle(ListarUsuariosQuery m, CancellationToken ct)
    {
        await permisos.ExigirAsync(true, ct);
        return await lectura.UsuariosAsync(null, m.Buscar, m.Activo, ct);
    }
}
