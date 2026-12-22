namespace Telefonia.Application.UseCases.Acceso.Commands.CambiarClave;

public sealed class CambiarClaveHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IIdentidad identidad,
    TimeProvider reloj,
    IEventoAccesoRepository eventos,
    ISesionRepository sesiones,
    Politica p) : IHandler<CambiarClaveCommand, bool>
{
    public async Task<bool> Handle(CambiarClaveCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var cuenta = (await permisos.ExigirAsync(false, ct)).Usuario;
        if (!identidad.Verificar(cuenta, m.ClaveActual))
        {
            eventos.Agregar(Registro.Evento(cuenta.Id, "CambiarClave", ahora, "Rechazado"));
            await tx.ConfirmarAsync(ct);
            throw new Rechazo(Motivo.Invalido, "Clave actual inválida.");
        }
        Claves.Establecer(cuenta, m.ClaveNueva, p, identidad);
        await sesiones.RevocarAsync(cuenta.Id, ct);
        eventos.Agregar(Registro.Evento(cuenta.Id, "CambiarClave", ahora));
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
