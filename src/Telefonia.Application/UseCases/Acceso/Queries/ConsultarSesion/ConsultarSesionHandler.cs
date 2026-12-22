namespace Telefonia.Application.UseCases.Acceso.Queries.ConsultarSesion;

public sealed class ConsultarSesionHandler(
    Permisos permisos) : IHandler<ConsultarSesionQuery, Perfil>
{
    public async Task<Perfil> Handle(ConsultarSesionQuery m, CancellationToken ct)
    {
        return Permisos.Proyectar((await permisos.ExigirAsync(false, ct)).Usuario);
    }
}
