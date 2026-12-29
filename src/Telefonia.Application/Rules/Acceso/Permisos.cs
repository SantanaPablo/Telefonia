namespace Telefonia.Application.Rules.Acceso;

public record Perfil(long Id, string Nombre, string Rol, string[] Acciones);
public record Ingreso(Guid SesionId, DateTime VencimientoUtc, Perfil Perfil);

public sealed class Permisos(ISesionRepository sesiones, IActor actor, TimeProvider reloj, Politica politica)
{
    public const string Admin = "Administrador";
    public const string Gestion = Admin + ",Operador";
    public static bool PuedeGestionar(Usuario usuario) => usuario.Rol.Nombre is Admin or "Operador";

    public Task<Usuario> InventarioAsync(bool escritura, CancellationToken ct) => OperativoAsync(escritura, ct);

    public async Task<Usuario> OperativoAsync(bool escritura, CancellationToken ct)
    {
        var usuario = (await ExigirAsync(false, ct)).Usuario;
        if (!PuedeGestionar(usuario) && (escritura || usuario.Rol.Nombre != "Consulta"))
            throw new Rechazo(Motivo.Denegado, "Acceso denegado.");
        return usuario;
    }
    public static Perfil Proyectar(Usuario usuario) => new(usuario.Id, usuario.Nombre, usuario.Rol.Nombre,
        usuario.Rol.Nombre == Admin
            ? ["MiCuenta", "AdministrarUsuarios", "ConsultarAuditoria", "ConsultarInventario", "GestionarCatalogos", "GestionarInventario", "ConsultarLineas", "GestionarLineas", "ConsultarEmpleados", "GestionarEmpleados", "ConsultarEntregas", "GestionarEntregas", "GestionarDevoluciones", "GestionarIncidentes", "GestionarTraspasos", "ConsultarPendientes", "ConsultarDevoluciones", "ConsultarIncidentes", "ConsultarTraspasos"]
            : PuedeGestionar(usuario)
                ? ["MiCuenta", "ConsultarInventario", "GestionarCatalogos", "GestionarInventario", "ConsultarLineas", "GestionarLineas", "ConsultarEmpleados", "GestionarEmpleados", "ConsultarEntregas", "GestionarEntregas", "GestionarDevoluciones", "GestionarIncidentes", "GestionarTraspasos", "ConsultarPendientes", "ConsultarDevoluciones", "ConsultarIncidentes", "ConsultarTraspasos"]
                : ["MiCuenta", "ConsultarInventario", "ConsultarLineas", "ConsultarEmpleados", "ConsultarEntregas", "ConsultarPendientes", "ConsultarDevoluciones", "ConsultarIncidentes", "ConsultarTraspasos"]);

    public static bool Vigente(Sesion s, DateTime ahora, Politica p) =>
        !s.Revocada && s.Usuario.Activo && ahora < s.InicioUtc.AddHours(p.DuracionHoras)
        && ahora < s.ActividadUtc.AddMinutes(p.InactividadMinutos);

    public async Task<Sesion> ExigirAsync(bool admin, CancellationToken ct)
    {
        var sesion = await sesiones.BuscarAsync(actor.SesionId, ct);
        if (sesion is null || !Vigente(sesion, reloj.GetUtcNow().UtcDateTime, politica))
            throw new Rechazo(Motivo.SinSesion, "Sesión inválida.");
        if (admin && sesion.Usuario.Rol.Nombre != Admin)
            throw new Rechazo(Motivo.Denegado, "Acceso denegado.");
        return sesion;
    }
}

public static class Registro
{
    public static EventoAcceso Evento(long? id, string accion, DateTime fecha, string resultado = "Correcto") =>
        new() { UsuarioId = id, Evento = accion, RegistradoUtc = fecha, Resultado = resultado };
}
