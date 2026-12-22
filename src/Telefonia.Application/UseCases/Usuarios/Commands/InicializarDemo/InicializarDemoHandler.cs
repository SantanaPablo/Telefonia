namespace Telefonia.Application.UseCases.Usuarios.Commands.InicializarDemo;

public sealed class InicializarDemoHandler(
    IUnitOfWork tx,
    IUsuarioRepository u,
    IRolRepository roles,
    IAuditoriaRepository audit,
    TimeProvider reloj,
    IIdentidad identidad,
    Politica p) : IHandler<InicializarDemoCommand, long>
{
    public async Task<long> Handle(InicializarDemoCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        if (await u.HayCuentasAsync(ct))
        {
            // Transición de la primera demo que dejó al administrador sin contraseña.
            var inicial = await u.PorLegajoAsync(Cuentas.Normalizar(m.Legajo), ct);
            if (inicial is not { Activo: false, PasswordHash: null } || inicial.Rol.Nombre != Permisos.Admin ||
                await u.AdministradoresAsync(ct) != 0) return 0;
            Claves.Establecer(inicial, m.Clave, p, identidad);
            inicial.Activo = true;
            audit.Agregar(Cuentas.Auditar(null, inicial, reloj.GetUtcNow().UtcDateTime,
                "Inicializacion", ("Activo", "False", "True")));
            await tx.ConfirmarAsync(ct);
            return inicial.Id;
        }
        long? autor = null;
        var cuenta = new Usuario();
        Cuentas.Validar(m.Legajo, m.Nombre, m.Correo);
        var legajo = Cuentas.Normalizar(m.Legajo);
        var correo = Cuentas.Normalizar(m.Correo);
        if (await u.DuplicadoAsync(legajo, correo, cuenta.Id, ct))
            throw new Rechazo(Motivo.Conflicto, "Legajo o correo registrado.");
        var rol = await roles.BuscarAsync(Permisos.Admin, ct) ?? throw new Rechazo(Motivo.Invalido, "Rol inválido.");
        cuenta.Legajo = m.Legajo.Trim();
        cuenta.LegajoNormalizado = legajo;
        cuenta.Nombre = m.Nombre.Trim();
        cuenta.Correo = m.Correo.Trim();
        cuenta.CorreoNormalizado = correo;
        cuenta.Rol = rol;
        Claves.Establecer(cuenta, m.Clave, p, identidad);
        cuenta.Activo = true;
        u.Agregar(cuenta);
        audit.Agregar(Cuentas.Auditar(autor, cuenta, reloj.GetUtcNow().UtcDateTime, "Inicializacion",
            ("Rol", null, rol.Nombre), ("Legajo", null, cuenta.Legajo), ("Nombre", null, cuenta.Nombre), ("Correo", null, cuenta.Correo)));
        await tx.ConfirmarAsync(ct);

        return cuenta.Id;
    }
}
