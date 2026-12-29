using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.Rules.Devoluciones;

public static class Cierres
{
    public static Rechazo Invalido(string mensaje) => new(Motivo.Invalido, mensaje);
    public static AsignacionDispositivo Validar(Dispositivo equipo, long asignacionId, DateTime fecha)
    {
        var actual = equipo.Asignaciones.SingleOrDefault(x => x.Hasta == null);
        if (equipo.EstadoOperativo != (byte)EstadoEquipo.Asignado || actual == null || actual.Id != asignacionId)
            throw Conflicto("La asignación del dispositivo ya no coincide.");
        ValidarCierre(actual.Desde, fecha);
        if (equipo.Movimientos.Any(x => x.FechaUtc > fecha))
            throw Conflicto("La fecha es anterior al último movimiento.");
        foreach (var uso in equipo.Usos)
        {
            if (uso.Hasta > fecha) throw Conflicto("Hay usos posteriores a la fecha indicada.");
            if (uso.Hasta == null) ValidarCierre(uso.Desde, fecha);
        }
        return actual;
    }

    public static EstadoEquipo Estado(DatosDevolucion datos, byte? usoActual)
    {
        if (!Enum.IsDefined(datos.CondicionStock) || (datos.UsoPermitido.HasValue && !Enum.IsDefined(datos.UsoPermitido.Value)))
            throw Invalido("Revisá condición y uso permitido.");
        return datos.Destino switch
        {
            DestinoDevolucion.Disponible when datos.UsoPermitido == null && usoActual == null =>
                throw Invalido("Para habilitar el equipo indicá el uso permitido."),
            DestinoDevolucion.Disponible => EstadoEquipo.Disponible,
            DestinoDevolucion.EnRevision => EstadoEquipo.EnRevision,
            DestinoDevolucion.Reparacion => EstadoEquipo.EnReparacion,
            DestinoDevolucion.Scrap => EstadoEquipo.PendienteScrap,
            _ => throw Invalido("Indicá el destino de la devolución.")
        };
    }

    public static void RegistrarMovimiento(Dispositivo equipo, EstadoEquipo siguiente, DateTime fecha,
        string tipo, string? motivo, string? sd, Auditoria cambio, int fila = 1)
    {
        var previo = (EstadoEquipo)equipo.EstadoOperativo;
        equipo.EstadoOperativo = (byte)siguiente;
        equipo.Version++;
        var movimiento = Operaciones.Movimiento(equipo, cambio.UsuarioId!.Value, fecha,
            cambio.OperacionId, fila, tipo, motivo, previo, null);
        movimiento.Sd = sd?.Trim();
        equipo.Movimientos.Add(movimiento);
        cambio.Dispositivo = equipo;
        cambio.Detallar("Estado", previo, siguiente);
        cambio.Detallar("FechaEfectiva", null, fecha);
        cambio.Detallar("SD", null, sd);
    }

    public static Auditoria Adicional(Auditoria principal, string accion, string modulo) => new()
    {
        OperacionId = principal.OperacionId, UsuarioId = principal.UsuarioId, RegistradoUtc = principal.RegistradoUtc,
        Modulo = modulo, Accion = accion
    };

    public static void Cerrar(Dispositivo equipo, AsignacionDispositivo asignacion, DateTime fecha, Auditoria cambio)
    {
        asignacion.Hasta = fecha;
        cambio.Detallar("AsignacionId", asignacion.Id, null);
        foreach (var uso in equipo.Usos.Where(x => x.Hasta == null))
        {
            uso.Hasta = fecha;
            cambio.Detallar("UsoId", uso.Id, null);
        }
    }
}
