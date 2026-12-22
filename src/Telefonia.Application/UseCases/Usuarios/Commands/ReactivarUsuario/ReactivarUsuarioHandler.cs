namespace Telefonia.Application.UseCases.Usuarios.Commands.ReactivarUsuario;

public sealed class ReactivarUsuarioHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IUsuarioRepository u,
    TimeProvider reloj,
    IAuditoriaRepository audit,
    ISesionRepository sesiones) : IHandler<ReactivarUsuarioCommand, bool>
{
    public async Task<bool> Handle(ReactivarUsuarioCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        var cuenta = await u.BuscarAsync(m.Id, ct) ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
        var ahora = reloj.GetUtcNow().UtcDateTime;
        if (cuenta.Activo) throw new Rechazo(Motivo.Conflicto, "La cuenta ya está activa.");
        if (cuenta.PasswordHash is null)
            throw new Rechazo(Motivo.Conflicto, "Primero asigná una contraseña a esta cuenta.");
        cuenta.Activo = true;
        audit.Agregar(Cuentas.Auditar(autor, cuenta, ahora, "ReactivarUsuario", ("Activo", "False", "True")));
        await sesiones.RevocarAsync(cuenta.Id, ct);
        await tx.ConfirmarAsync(ct);

        return true;
    }
}
