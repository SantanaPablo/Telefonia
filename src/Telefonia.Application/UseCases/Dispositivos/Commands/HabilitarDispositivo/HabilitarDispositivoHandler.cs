namespace Telefonia.Application.UseCases.Dispositivos.Commands.HabilitarDispositivo;

public sealed class HabilitarDispositivoHandler(
    Permisos permisos,
    IDispositivoRepository equipos,
    IUnitOfWork tx,
    TimeProvider reloj,
    IAuditoriaRepository auditoria) : IHandler<HabilitarDispositivoCommand, ResultadoEquipo>
{
    public async Task<ResultadoEquipo> Handle(HabilitarDispositivoCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        if (!Enum.IsDefined(m.UsoPermitido)) throw new Rechazo(Motivo.Invalido, "Indicá el uso permitido.");
        var reintento = Reintento.Crear(m.ClaveReintento, "Habilitar", new { m.Id, m.Version, m.UsoPermitido, m.Motivo });
        if (reintento != null)
        {
            var previos = await equipos.ReintentoAsync(actor.Id, reintento.Clave, ct);
            if (previos.Count > 0)
            {
                reintento.Comprobar(previos[0]);
                return Operaciones.Resultado(previos[0], actor);
            }
        }
        var equipo = await equipos.ParaActualizarAsync(m.Id, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Equipo inexistente.");
        if (equipo.Version != m.Version)
            throw new Rechazo(Motivo.Conflicto, "La ficha cambió. Volvé a consultarla.");
        if (equipo.EstadoOperativo != (byte)EstadoEquipo.EnRevision)
            throw new Rechazo(Motivo.Conflicto, "Solo se habilitan equipos en revisión.");
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var operacion = Guid.NewGuid();
        var cambio = Bitacora.Cambio(actor.Id, ahora, "HabilitarDispositivo", operacion,
            ("UsoPermitido", ((UsoEquipo?)equipo.UsoPermitido)?.ToString(), m.UsoPermitido.ToString()),
            ("EstadoOperativo", nameof(EstadoEquipo.EnRevision), nameof(EstadoEquipo.Disponible)),
            ("Motivo", null, m.Motivo));
        cambio.Dispositivo = equipo;
        auditoria.Agregar(cambio);
        equipo.UsoPermitido = (byte)m.UsoPermitido;
        equipo.EstadoOperativo = (byte)EstadoEquipo.Disponible;
        equipo.Version++;
        var alta = Operaciones.Movimiento(equipo, actor.Id, ahora, operacion, 1,
            "Habilitacion", m.Motivo, EstadoEquipo.EnRevision, reintento);
        equipo.Movimientos.Add(alta);
        await tx.ConfirmarAsync(ct);
        return Operaciones.Resultado(alta, actor);
    }
}
