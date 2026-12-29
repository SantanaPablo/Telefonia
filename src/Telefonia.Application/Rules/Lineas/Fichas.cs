namespace Telefonia.Application.Rules.Lineas;

public record DatosEmpleado(string Legajo, string Nombre, string Apellido, string? Correo = null,
    string? Cargo = null, string? Sector = null, string? Base = null, string? Gerencia = null, string? Cabecera = null);
public record EmpleadoDto(long EmpleadoId, string Legajo, string Nombre, string Apellido, bool Activo,
    ContextoLaboral? Laboral, List<LineaEmpleado>? Asignaciones = null, List<Rules.Entregas.EquipoEmpleado>? Equipos = null);
public record ContextoLaboral(string? Correo, string? Cargo, string? Sector, string? Base, string? Gerencia, string? Cabecera);
public record PrestadorDto(long PrestadorId, string Nombre);
public record PlanDto(long PlanId, string NombreServicio, PrestadorDto Prestador);
public record TitularDto(long AsignacionId, EmpleadoDto Empleado, DateTime Desde, DateTime? Hasta);
public record PeriodoPlanDto(long LineaPlanId, PlanDto Plan, DateTime Desde, DateTime? Hasta);
public record UsoDto(long UsoId, long? DispositivoId, long? ModeloId, bool EsEquipoPropio, string? DescripcionEquipoPropio,
    DateTime Desde, DateTime? Hasta);
public record LineaDto(long LineaId, string Numero, EstadoServicio EstadoServicio, TitularDto? Titular, PeriodoPlanDto? Plan, UsoDto? Uso, bool Corporativa, DateTime? TransferidaUtc);
public record HistorialLinea(long LineaId, List<TitularDto> Titulares, List<PeriodoPlanDto> Planes, List<UsoDto> Usos);

public static class Fichas
{
    public static string Requerido(string? dato) => string.IsNullOrWhiteSpace(dato)
        ? throw new Rechazo(Motivo.Invalido, "Completá los campos obligatorios.") : dato.Trim();

    public static void ValidarPagina(int pagina, int tamano)
    {
        if (pagina < 1 || tamano is < 1 or > 100 || (long)pagina * tamano > int.MaxValue)
            throw new Rechazo(Motivo.Invalido, "Revisá la página y el tamaño (1 a 100).");
    }

    public static DatosEmpleado Validar(DatosEmpleado d)
    {
        var legajo = Cuentas.Normalizar(Requerido(d.Legajo));
        if (legajo.Length > 191) throw new Rechazo(Motivo.Invalido, "Legajo demasiado largo.");
        var correo = string.IsNullOrWhiteSpace(d.Correo) ? null : d.Correo.Trim();
        if (correo != null) Cuentas.Validar(legajo, d.Nombre, correo);
        return d with { Legajo = legajo, Nombre = Requerido(d.Nombre), Apellido = Requerido(d.Apellido), Correo = correo };
    }

    public static EmpleadoDto Empleado(Empleado e, Usuario actor) =>
        new(e.Id, e.Legajo, e.Nombre, e.Apellido, e.Activo, Permisos.PuedeGestionar(actor)
            ? new(e.Correo, e.Cargo, e.Sector, e.Base, e.Gerencia, e.Cabecera) : null);

    public static PrestadorDto Prestador(Prestador p) => new(p.Id, p.Nombre);
    public static PlanDto Plan(PlanServicio p) => new(p.Id, p.NombreServicio, Prestador(p.Prestador));
    private static DateTime Utc(DateTime t) => DateTime.SpecifyKind(t, DateTimeKind.Utc);
    private static DateTime? Fin(DateTime? t) => t.HasValue ? Utc(t.Value) : null;

    public static LineaEmpleado Asignacion(LineaEmpleado x) => x with { Desde = Utc(x.Desde), Hasta = Fin(x.Hasta) };

    public static HistorialLinea Historial(Linea l, Usuario actor) => new(l.Id,
        l.Asignaciones.OrderBy(x => x.Desde).Select(x => new TitularDto(x.Id, Empleado(x.Empleado, actor), Utc(x.Desde), Fin(x.Hasta))).ToList(),
        l.Planes.OrderBy(x => x.Desde).Select(x => new PeriodoPlanDto(x.Id, Plan(x.Plan), Utc(x.Desde), Fin(x.Hasta))).ToList(),
        l.Usos.OrderBy(x => x.Desde).Select(x => new UsoDto(x.Id, x.DispositivoId, x.Dispositivo?.ModeloId,
            x.EsEquipoPropio, x.DescripcionEquipoPropio, Utc(x.Desde), Fin(x.Hasta))).ToList());

    public static LineaDto Linea(Linea l, Usuario actor, DateTime fecha)
    {
        var h = Historial(l, actor);
        return new(l.Id, l.Numero, (EstadoServicio)l.EstadoServicio,
            h.Titulares.SingleOrDefault(x => Vigencias.Vigente(x.Desde, x.Hasta, fecha)),
            h.Planes.SingleOrDefault(x => Vigencias.Vigente(x.Desde, x.Hasta, fecha)),
            h.Usos.SingleOrDefault(x => Vigencias.Vigente(x.Desde, x.Hasta, fecha)),
            l.TransferidaUtc == null || l.TransferidaUtc > fecha, Fin(l.TransferidaUtc));
    }
}
