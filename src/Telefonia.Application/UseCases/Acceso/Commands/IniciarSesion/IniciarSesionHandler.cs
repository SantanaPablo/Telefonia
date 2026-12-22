namespace Telefonia.Application.UseCases.Acceso.Commands.IniciarSesion;

public sealed class IniciarSesionHandler(
    IUnitOfWork tx,
    IUsuarioRepository u,
    ISesionRepository sesiones,
    IEventoAccesoRepository eventos,
    TimeProvider reloj,
    Politica p,
    IIdentidad identidad) : IHandler<IniciarSesionCommand, Ingreso>
{
    public async Task<Ingreso> Handle(IniciarSesionCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var cuenta = await u.PorLegajoAsync(Cuentas.Normalizar(m.Legajo), ct);
        var ahora = reloj.GetUtcNow().UtcDateTime;
        if (cuenta?.BloqueoHasta <= ahora)
        {
            cuenta.BloqueoHasta = null;
            cuenta.Fallos = 0;
        }
        if (cuenta is not { Activo: true, BloqueoHasta: null } || !identidad.Verificar(cuenta, m.Clave))
        {
            if (cuenta is { Activo: true, BloqueoHasta: null } && ++cuenta.Fallos >= p.Intentos)
                cuenta.BloqueoHasta = ahora.AddMinutes(p.BloqueoMinutos);
            eventos.Agregar(Registro.Evento(cuenta?.Id, "Ingreso", ahora, "Rechazado"));
            await tx.ConfirmarAsync(ct);
            throw new Rechazo(Motivo.SinSesion, "Credenciales inválidas.");
        }
        cuenta.Fallos = 0;
        var sesion = new Sesion { Id = Guid.NewGuid(), Usuario = cuenta, InicioUtc = ahora, ActividadUtc = ahora };
        sesiones.Agregar(sesion);
        eventos.Agregar(Registro.Evento(cuenta.Id, "Ingreso", ahora));
        await tx.ConfirmarAsync(ct);
        return new(sesion.Id, ahora.AddHours(p.DuracionHoras), Permisos.Proyectar(cuenta));
    }
}
