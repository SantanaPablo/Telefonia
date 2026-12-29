namespace Telefonia.Application.Rules.Inventario;

public static class Disponibilidad
{
    public static bool Admite(EstadoEquipo estado, UsoEquipo? uso, Modalidad? modalidad) =>
        estado == EstadoEquipo.Disponible && uso switch
        {
            UsoEquipo.Ambos => true,
            UsoEquipo.Permanente => modalidad is null or Modalidad.Entrega,
            UsoEquipo.SoloMuleto => modalidad is null or Modalidad.Prestamo,
            _ => false
        };

    public static byte[] Usos(Modalidad? modalidad) =>
        Enum.GetValues<UsoEquipo>().Where(u => Admite(EstadoEquipo.Disponible, u, modalidad))
            .Select(u => (byte)u).ToArray();

    public static void ValidarFiltro(FiltroInventario filtro)
    {
        if (filtro.Pagina < 1 || filtro.Tamano < 1 || (long)filtro.Pagina * filtro.Tamano > int.MaxValue)
            throw new Rechazo(Motivo.Invalido, "Paginación inválida.");
        if (filtro.Imei != null) Identificacion.Validar(filtro.Imei);
    }

    public static FichaEquipo Ficha(Dispositivo d, Usuario actor)
    {
        var estado = (EstadoEquipo)d.EstadoOperativo;
        var uso = (UsoEquipo?)d.UsoPermitido;
        var actual = d.Movimientos.OrderByDescending(x => x.FechaUtc).ThenByDescending(x => x.Id).FirstOrDefault();
        var acciones = new List<string> { "ConsultarHistorial" };
        if (Permisos.PuedeGestionar(actor))
        {
            acciones.Add("EditarObservaciones");
            if (Admite(estado, uso, Modalidad.Entrega)) acciones.Add("RegistrarEntrega");
            if (Admite(estado, uso, Modalidad.Prestamo)) acciones.Add("RegistrarPrestamo");
            if (estado == EstadoEquipo.EnRevision) acciones.Add("Habilitar");
        }
        var vigente = d.Asignaciones.SingleOrDefault(x => x.Hasta == null);
        var responsable = vigente?.Empleado;
        var numeros = d.Usos.Where(x => x.Hasta == null).Select(x => x.Linea.Numero).Order().ToArray();
        return new(d.Id, Catalogos.Proyectar(d.Modelo), d.ImeiPrincipal, d.ImeiSecundario,
            estado == EstadoEquipo.Transferido ? "Particular" : d.Propietario, d.FechaClaro, (CondicionStock)d.CondicionStock, d.CondicionFisica,
            uso, estado, d.Observaciones, estado == EstadoEquipo.Disponible ? actual?.Motivo : null,
            d.Version, Admite(estado, uso, Modalidad.Entrega), Admite(estado, uso, Modalidad.Prestamo), acciones.ToArray(),
            vigente?.EmpleadoId, responsable == null ? null : $"{responsable.Nombre} {responsable.Apellido}",
            (Modalidad?)vigente?.Modalidad, numeros, vigente?.Modalidad == (byte)Modalidad.Prestamo,
            d.TitularParticularId, Permisos.PuedeGestionar(actor) ? d.TitularExterno : null,
            estado == EstadoEquipo.Transferido ? d.Propietario : null);
    }

    public static MovimientoDto Proyectar(Movimiento m) => new(m.Id, m.OperacionId,
        DateTime.SpecifyKind(m.FechaUtc, DateTimeKind.Utc), m.Tipo, m.Motivo,
        (EstadoEquipo?)m.EstadoAnterior, (EstadoEquipo)m.EstadoNuevo, m.EntregaId, m.Sd ?? m.Entrega?.Sd,
        m.Tipo == "Despacho" ? null : m.Entrega?.EmpleadoId,
        m.DispositivoId == m.Entrega?.DispositivoId ? m.Entrega.Linea?.Numero : null,
        (Modalidad?)m.Entrega?.Modalidad, m.UsuarioId);

    public static MovimientoDto Historial(Movimiento m, Usuario actor)
    {
        var responsable = m.Dispositivo.Asignaciones.SingleOrDefault(x =>
            Lineas.Vigencias.Vigente(x.Desde, x.Hasta, m.FechaUtc));
        var numeros = m.Dispositivo.Usos.Where(x => Lineas.Vigencias.Vigente(x.Desde, x.Hasta, m.FechaUtc))
            .Select(x => x.Linea.Numero).Order().ToArray();
        return Proyectar(m) with
        {
            EmpleadoId = responsable?.EmpleadoId, Modalidad = (Modalidad?)responsable?.Modalidad,
            OperadorId = Permisos.PuedeGestionar(actor) ? m.UsuarioId : null, LineasEnUso = numeros
        };
    }
}
