using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.Rules.Entregas;

public static class ReglasEntrega
{
    public static Rechazo Invalido(string mensaje) => new(Motivo.Invalido, mensaje);

    public static void ValidarFila(Salida s)
    {
        if ((s.DispositivoId == null) == (s.Imei == null)) throw Invalido("Indicá el ID o un IMEI del equipo.");
        if (s.Imei != null) Identificacion.Validar(s.Imei);
        if (!Enum.IsDefined(s.Medio) || !Enum.IsDefined(s.Modalidad)) throw Invalido("Revisá medio y modalidad.");
        if (s.LineaId == null && s.UsoAnteriorId != null) throw Invalido("El traslado requiere una línea.");
        if (s.Medio == MedioEntrega.EnMano && s.Guia != null) throw Invalido("La guía corresponde a un despacho.");
        if (s.Medio != MedioEntrega.EnMano && (s.ReceptorId != null || s.ReceptorExterno != null))
            throw Invalido("Registrá el receptor cuando se confirme la recepción.");
        if (s.ReceptorId != null && s.ReceptorExterno != null) throw Invalido("Indicá un solo receptor.");
    }

    public static void Equipo(Dispositivo equipo, Salida s, DateTime fecha, bool recepcion)
    {
        if (s.Version.HasValue && equipo.Version != s.Version) throw Conflicto("La ficha cambió. Revisá las observaciones.");
        var estado = (EstadoEquipo)equipo.EstadoOperativo;
        if (recepcion ? estado != EstadoEquipo.EnTransito :
            !Disponibilidad.Admite(estado, (UsoEquipo?)equipo.UsoPermitido, s.Modalidad))
            throw Conflicto("El estado o uso permitido no admite esta operación.");
        ValidarInicio(equipo.Asignaciones.Select(x => x.Hasta), fecha);
        if (equipo.Movimientos.Any(x => x.FechaUtc > fecha))
            throw Conflicto("La salida no puede preceder al último movimiento.");
        foreach (var uso in equipo.Usos.Where(x => x.Hasta == null || x.Hasta > fecha))
            if (!uso.Linea.Asignaciones.Any(x => x.EmpleadoId == s.EmpleadoId && x.Desde <= fecha && x.Hasta == null))
                throw Conflicto("Hay una línea instalada que no corresponde al destinatario.");
    }

    public static UsoLineaEquipo? ValidarLinea(Linea linea, Salida s, long equipoId, DateTime fecha)
    {
        if (linea.EstadoServicio != (byte)EstadoServicio.Activa ||
            !linea.Asignaciones.Any(x => x.EmpleadoId == s.EmpleadoId && x.Desde <= fecha && x.Hasta == null))
            throw Conflicto("La línea debe estar activa y asignada al destinatario en la fecha indicada.");
        ValidarInicio(linea.Usos.Where(x => x.Hasta != null).Select(x => x.Hasta), fecha);
        var uso = linea.Usos.SingleOrDefault(x => x.Hasta == null);
        if (uso?.DispositivoId == equipoId && uso.Desde <= fecha && s.UsoAnteriorId == null) return uso;
        if (uso?.Id != s.UsoAnteriorId) throw Conflicto("Confirmá el traslado con el uso anterior vigente.");
        if (uso != null) ValidarCierre(uso.Desde, fecha);
        return uso;
    }

    public static FiltroEntregas Filtro(FiltroEntregas f)
    {
        Fichas.ValidarPagina(f.Pagina, f.Tamano);
        if (f.Imei != null) Identificacion.Validar(f.Imei);
        if (f.Desde >= f.Hasta) throw Invalido("El período es inválido.");
        return f with { Legajo = f.Legajo == null ? null : Cuentas.Normalizar(f.Legajo), Sd = f.Sd?.Trim() };
    }

    public static DateTime Utc(DateTime fecha) => DateTime.SpecifyKind(fecha, DateTimeKind.Utc);

    public static EntregaDto Proyectar(Entrega e, Usuario actor, bool pendiente)
    {
        var gestion = Permisos.PuedeGestionar(actor);
        var receptor = e.Receptor == null ? e.ReceptorExterno : $"{e.Receptor.Nombre} {e.Receptor.Apellido}";
        return new(e.Id, e.OperacionId, e.Fila, e.DispositivoId, e.Dispositivo.ImeiPrincipal, e.Dispositivo.ImeiSecundario,
            e.EmpleadoId, e.Empleado.Legajo, $"{e.Empleado.Nombre} {e.Empleado.Apellido}", e.LineaId, e.Linea?.Numero,
            e.AnteriorId, e.Anterior?.ImeiPrincipal, e.Sd, Utc(e.FechaSalida),
            e.FechaRecepcion.HasValue ? Utc(e.FechaRecepcion.Value) : null, (MedioEntrega)e.Medio, (Modalidad)e.Modalidad,
            (CondicionStock)e.CondicionStock, e.CondicionFisica, gestion ? e.ReceptorId : null, gestion ? receptor : null,
            gestion ? e.Guia : null, gestion ? e.Notas : null, gestion ? e.UsuarioId : null, gestion ? e.RecibidoPorId : null,
            e.Asignacion?.Id, e.FechaRecepcion == null ? "Recepcion" : pendiente && e.Asignacion?.Hasta == null ? "Devolucion" : null);
    }
}
