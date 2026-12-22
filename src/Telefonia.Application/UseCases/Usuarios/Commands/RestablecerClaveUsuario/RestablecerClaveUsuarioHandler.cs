namespace Telefonia.Application.UseCases.Usuarios.Commands.RestablecerClaveUsuario;

public sealed class RestablecerClaveUsuarioHandler(
    IUnitOfWork tx, Permisos permisos, IUsuarioRepository usuarios, ISesionRepository sesiones,
    IAuditoriaRepository auditoria, IEventoAccesoRepository eventos,
    IIdentidad identidad, Politica politica, TimeProvider reloj) : IHandler<RestablecerClaveUsuarioCommand, bool>
{
    public async Task<bool> Handle(RestablecerClaveUsuarioCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        if (autor == m.Id)
            throw new Rechazo(Motivo.Invalido, "Para cambiar tu contraseña usá el cambio de clave propia.");
        var cuenta = await usuarios.BuscarAsync(m.Id, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Cuenta inexistente.");
        Claves.Establecer(cuenta, m.ClaveNueva, politica, identidad);
        await sesiones.RevocarAsync(cuenta.Id, ct);
        var ahora = reloj.GetUtcNow().UtcDateTime;
        auditoria.Agregar(Cuentas.Auditar(autor, cuenta, ahora, "RestablecerClaveUsuario"));
        eventos.Agregar(Registro.Evento(cuenta.Id, "RestablecerClaveUsuario", ahora));
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
