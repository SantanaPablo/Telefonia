namespace Telefonia.Application.UseCases.Dispositivos.Commands.ActualizarObservaciones;

public sealed class ActualizarObservacionesHandler(
    Permisos permisos,
    IDispositivoRepository equipos,
    IUnitOfWork tx,
    TimeProvider reloj,
    IAuditoriaRepository auditoria) : IHandler<ActualizarObservacionesCommand, FichaEquipo>
{
    public async Task<FichaEquipo> Handle(ActualizarObservacionesCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        var equipo = await equipos.ParaActualizarAsync(m.Id, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Equipo inexistente.");
        if (equipo.Version != m.Version)
            throw new Rechazo(Motivo.Conflicto, "La ficha cambió. Volvé a consultarla.");
        if (equipo.Observaciones == m.Observaciones) return Disponibilidad.Ficha(equipo, actor);
        if (string.IsNullOrWhiteSpace(m.Motivo)) throw new Rechazo(Motivo.Invalido, "Indicá el motivo de la edición.");
        var cambio = Bitacora.Cambio(actor.Id, reloj.GetUtcNow().UtcDateTime, "ActualizarObservaciones", Guid.NewGuid(),
            ("Observaciones", equipo.Observaciones, m.Observaciones), ("Motivo", null, m.Motivo));
        cambio.Dispositivo = equipo;
        auditoria.Agregar(cambio);
        equipo.Observaciones = m.Observaciones;
        equipo.Version++;
        await tx.ConfirmarAsync(ct);
        return Disponibilidad.Ficha(equipo, actor);
    }
}
