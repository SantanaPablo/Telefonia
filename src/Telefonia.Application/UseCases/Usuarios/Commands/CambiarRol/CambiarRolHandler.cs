namespace Telefonia.Application.UseCases.Usuarios.Commands.CambiarRol;

public sealed class CambiarRolHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IUsuarioRepository u,
    TimeProvider reloj,
    IAuditoriaRepository audit,
    ISesionRepository sesiones,
    IRolRepository roles) : IHandler<CambiarRolCommand, bool>
{
    public async Task<bool> Handle(CambiarRolCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        var cuenta = await u.BuscarAsync(m.Id, ct) ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var rol = await roles.BuscarAsync(m.Rol, ct) ?? throw new Rechazo(Motivo.Invalido, "Rol inválido.");
        if (cuenta.RolId == rol.Id) return true;
        Cuentas.ProtegerUltimo(cuenta, await u.AdministradoresAsync(ct));
        audit.Agregar(Cuentas.Auditar(autor, cuenta, ahora, "CambiarRol", ("Rol", cuenta.Rol.Nombre, rol.Nombre)));
        cuenta.Rol = rol;

        await sesiones.RevocarAsync(cuenta.Id, ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
