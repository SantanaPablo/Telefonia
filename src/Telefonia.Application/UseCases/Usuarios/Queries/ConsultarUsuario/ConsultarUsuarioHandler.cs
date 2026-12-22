namespace Telefonia.Application.UseCases.Usuarios.Queries.ConsultarUsuario;

public sealed class ConsultarUsuarioHandler(
    Permisos permisos,
    IConsultas lectura) : IHandler<ConsultarUsuarioQuery, Ficha>
{
    public async Task<Ficha> Handle(ConsultarUsuarioQuery m, CancellationToken ct)
    {
        await permisos.ExigirAsync(true, ct);
        return (await lectura.UsuariosAsync(m.Id, null, null, ct)).SingleOrDefault()
            ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
    }
}
