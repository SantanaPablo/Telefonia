namespace Telefonia.Application.UseCases.Usuarios.Commands.DesactivarUsuario;

public sealed class DesactivarUsuarioHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IUsuarioRepository u,
    TimeProvider reloj,
    IAuditoriaRepository audit,
    ISesionRepository sesiones) : IHandler<DesactivarUsuarioCommand, bool>
{
    public async Task<bool> Handle(DesactivarUsuarioCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        var cuenta = await u.BuscarAsync(m.Id, ct) ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
        var ahora = reloj.GetUtcNow().UtcDateTime;
        if (!cuenta.Activo) return true;
        Cuentas.ProtegerUltimo(cuenta, await u.AdministradoresAsync(ct));
        audit.Agregar(Cuentas.Auditar(autor, cuenta, ahora, "DesactivarUsuario",
            ("Activo", cuenta.Activo.ToString(), "False")));
        cuenta.Activo = false;

        await sesiones.RevocarAsync(cuenta.Id, ct);
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
