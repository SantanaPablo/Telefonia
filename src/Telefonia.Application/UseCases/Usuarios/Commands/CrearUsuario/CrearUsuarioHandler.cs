namespace Telefonia.Application.UseCases.Usuarios.Commands.CrearUsuario;

public sealed class CrearUsuarioHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IUsuarioRepository u,
    IRolRepository roles,
    IAuditoriaRepository audit,
    TimeProvider reloj,
    IIdentidad identidad,
    Politica p) : IHandler<CrearUsuarioCommand, long>
{
    public async Task<long> Handle(CrearUsuarioCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var autor = (await permisos.ExigirAsync(true, ct)).UsuarioId;
        var cuenta = new Usuario();
        Cuentas.Validar(m.Legajo, m.Nombre, m.Correo);
        var legajo = Cuentas.Normalizar(m.Legajo);
        var correo = Cuentas.Normalizar(m.Correo);
        if (await u.DuplicadoAsync(legajo, correo, cuenta.Id, ct))
            throw new Rechazo(Motivo.Conflicto, "Legajo o correo registrado.");
        var rol = await roles.BuscarAsync(m.Rol, ct) ?? throw new Rechazo(Motivo.Invalido, "Rol inválido.");
        cuenta.Legajo = m.Legajo.Trim();
        cuenta.LegajoNormalizado = legajo;
        cuenta.Nombre = m.Nombre.Trim();
        cuenta.Correo = m.Correo.Trim();
        cuenta.CorreoNormalizado = correo;
        cuenta.Rol = rol;
        Claves.Establecer(cuenta, m.Clave, p, identidad);
        cuenta.Activo = true;
        u.Agregar(cuenta);
        audit.Agregar(Cuentas.Auditar(autor, cuenta, reloj.GetUtcNow().UtcDateTime, "CrearUsuario",
            ("Rol", null, rol.Nombre), ("Legajo", null, cuenta.Legajo), ("Nombre", null, cuenta.Nombre), ("Correo", null, cuenta.Correo)));
        await tx.ConfirmarAsync(ct);

        return cuenta.Id;
    }
}
