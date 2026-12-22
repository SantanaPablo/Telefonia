namespace Telefonia.Application.UseCases.Usuarios.Commands.EditarUsuario;

public sealed class EditarUsuarioHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IUsuarioRepository u,
    TimeProvider reloj,
    IAuditoriaRepository audit,
    ISesionRepository sesiones) : IHandler<EditarUsuarioCommand, bool>
{
    public async Task<bool> Handle(EditarUsuarioCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        var cuenta = await u.BuscarAsync(m.Id, ct) ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
        var ahora = reloj.GetUtcNow().UtcDateTime;
        Cuentas.Validar(m.Legajo, m.Nombre, m.Correo);
        var legajo = Cuentas.Normalizar(m.Legajo);
        var correo = Cuentas.Normalizar(m.Correo);
        if (await u.DuplicadoAsync(legajo, correo, cuenta.Id, ct))
            throw new Rechazo(Motivo.Conflicto, "Legajo o correo registrado.");
        var cambioCorreo = cuenta.CorreoNormalizado != correo;
        var cambio = Cuentas.Auditar(autor, cuenta, ahora, "EditarUsuario",
            ("Legajo", cuenta.Legajo, m.Legajo.Trim()), ("Nombre", cuenta.Nombre, m.Nombre.Trim()), ("Correo", cuenta.Correo, m.Correo.Trim()));
        if (cambio.Detalles.Count == 0) return true;
        cuenta.Legajo = m.Legajo.Trim();
        cuenta.LegajoNormalizado = legajo;
        cuenta.Nombre = m.Nombre.Trim();
        cuenta.Correo = m.Correo.Trim();
        cuenta.CorreoNormalizado = correo;
        if (cambioCorreo) await sesiones.RevocarAsync(cuenta.Id, ct);
        audit.Agregar(cambio);
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
