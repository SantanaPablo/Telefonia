namespace Telefonia.Application.Rules.Lineas;

public enum AccionUso { Retirar = 1, Reemplazar = 2 }
public record ResolucionUso(AccionUso Accion, long? DispositivoId = null, long? LineaNuevaId = null);
public record DestinoUso(long? DispositivoId = null, bool EsEquipoPropio = false, string? DescripcionEquipoPropio = null);

public static class Vigencias
{
    public static Rechazo Conflicto(string motivo) => new(Motivo.Conflicto, motivo);
    public static Rechazo Falta(string entidad) => new(Motivo.Inexistente, $"No existe {entidad}.");

    public static DateTime Instante(DateTimeOffset fecha)
    {
        if (fecha.UtcDateTime.Year < 1000) throw new Rechazo(Motivo.Invalido, "Revisá la fecha efectiva.");
        // La persistencia tiene precisión de microsegundos.
        return new DateTime(fecha.UtcTicks - fecha.UtcTicks % 10, DateTimeKind.Utc);
    }

    public static bool Vigente(DateTime desde, DateTime? hasta, DateTime fecha) =>
        desde <= fecha && (hasta == null || fecha < hasta);

    public static void ValidarInicio(IEnumerable<DateTime?> fines, DateTime fecha)
    {
        if (fines.Any(fin => fin == null || fin > fecha))
            throw Conflicto("La vigencia se superpone con otra.");
    }

    public static void ValidarCierre(DateTime desde, DateTime fecha)
    {
        if (fecha <= desde) throw Conflicto("El cierre debe ser posterior al inicio.");
    }

    public static void ValidarNumero(string? numero)
    {
        if (numero?.Length != 10 || !numero.All(char.IsAsciiDigit))
            throw new Rechazo(Motivo.Invalido, "El número debe tener diez dígitos sin prefijos ni separadores.");
    }

    public static void ValidarEstado(EstadoServicio estado)
    {
        if (!Enum.IsDefined(estado)) throw new Rechazo(Motivo.Invalido, "Estado de servicio inválido.");
    }

    public static void ValidarDestino(DestinoUso destino)
    {
        if (destino.EsEquipoPropio == destino.DispositivoId.HasValue ||
            (!destino.EsEquipoPropio && destino.DescripcionEquipoPropio != null))
            throw new Rechazo(Motivo.Invalido, "Indicá equipo propio o dispositivo de inventario.");
    }

    public static void ExigirCorporativa(Linea linea)
    {
        if (linea.TransferidaUtc != null) throw Conflicto("La línea se transfirió a un particular.");
    }

    public static void ValidarEquipoReceptor(Dispositivo? equipo, long empleadoId)
    {
        if (equipo == null) throw Falta("el dispositivo");
        if ((EstadoEquipo)equipo.EstadoOperativo is EstadoEquipo.Robado or EstadoEquipo.Extraviado or
            EstadoEquipo.Transferido or EstadoEquipo.PendienteScrap or EstadoEquipo.EnReparacion)
            throw Conflicto("El dispositivo no admite la instalación de una línea.");
        if (equipo.EstadoOperativo == (byte)EstadoEquipo.EnTransito)
            throw Conflicto("El dispositivo está en tránsito.");
        if (equipo.Asignaciones.Any(x => x.Hasta == null && x.EmpleadoId != empleadoId))
            throw Conflicto("El dispositivo está a cargo de otro empleado.");
    }

    public static void ValidarTitular(Empleado? empleado)
    {
        if (empleado == null) throw Falta("el empleado");
        if (!empleado.Activo) throw Conflicto("El empleado está inactivo.");
    }

    public static AsignacionLinea Titular(Linea linea, long id, DateTime fecha)
    {
        var titular = linea.Asignaciones.SingleOrDefault(x => x.Hasta == null);
        if (titular == null || titular.Id != id) throw Conflicto("La asignación ya no coincide.");
        ValidarCierre(titular.Desde, fecha);
        return titular;
    }

    public static UsoLineaEquipo? ParaRetirar(Linea linea, ResolucionUso? decision, DateTime fecha)
    {
        var uso = linea.Usos.SingleOrDefault(x => x.Hasta == null);
        ValidarInicio(linea.Usos.Where(x => x.Hasta != null).Select(x => x.Hasta), fecha);
        if (uso == null && decision == null) return null;
        if (uso == null || decision == null || uso.DispositivoId != decision.DispositivoId)
            throw Conflicto("Revisá el uso vigente y confirmá el retiro o reemplazo.");
        ValidarCierre(uso.Desde, fecha);
        if (!Enum.IsDefined(decision.Accion) || (decision.Accion == AccionUso.Reemplazar) != decision.LineaNuevaId.HasValue ||
            (decision.LineaNuevaId.HasValue && uso.DispositivoId == null))
            throw new Rechazo(Motivo.Invalido, "Revisá la decisión de retiro o reemplazo.");
        return uso;
    }

    public static void ValidarReemplazo(Linea candidata, long empleadoId, DateTime fecha)
    {
        if (candidata.EstadoServicio != (byte)EstadoServicio.Activa ||
            !candidata.Asignaciones.Any(x => x.EmpleadoId == empleadoId && x.Desde <= fecha && x.Hasta == null))
            throw Conflicto("La línea de reemplazo debe estar activa y a nombre del mismo empleado.");
        ValidarInicio(candidata.Usos.Select(x => x.Hasta), fecha);
    }
}
