namespace Telefonia.Application.UseCases.Acceso.Commands.ValidarSesion;

public sealed class ValidarSesionHandler(
    IUnitOfWork tx,
    Permisos permisos,
    TimeProvider reloj) : IHandler<ValidarSesionCommand, Perfil>
{
    public async Task<Perfil> Handle(ValidarSesionCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var sesion = await permisos.ExigirAsync(false, ct);
        sesion.ActividadUtc = reloj.GetUtcNow().UtcDateTime;
        await tx.ConfirmarAsync(ct);
        return Permisos.Proyectar(sesion.Usuario);
    }
}
