namespace Telefonia.Application.Rules.Devoluciones;

public enum DestinoDevolucion { EnRevision = 1, Disponible, Reparacion, Scrap }
public enum TipoIncidente { Robo = 1, Extravio }
public record ReferenciaCierre(long Id, long? DispositivoId, long? LineaId, long AsignacionId);
public record ResultadoCierre(Guid OperacionId, List<ReferenciaCierre> Referencias);
public record DatosMotivo(string Nombre);
public record MotivoDto(long Id, string Nombre);
public record DatosDevolucion(long MotivoId, DestinoDevolucion Destino, CondicionStock CondicionStock,
    string? CondicionFisica = null, UsoEquipo? UsoPermitido = null, string? Sd = null, string? Observaciones = null);
public record FilaDevolucion(long AsignacionId, DateTimeOffset FechaDevolucion, DatosDevolucion Datos,
    long? DispositivoId = null, string? Imei = null);
public record LoteDevoluciones(int Cantidad, List<FilaDevolucion> Filas);
public record RevisionDevolucion(int Fila, long? DispositivoId, long? EmpleadoId, List<string> Errores);
public record RevisionDevoluciones(bool Valido, List<RevisionDevolucion> Filas);
public record ReporteIncidente(long DispositivoId, long AsignacionId, TipoIncidente Tipo,
    DateTimeOffset? FechaIncidente = null, string? Sd = null, string? Observaciones = null);
public record Recuperacion(DateTimeOffset Fecha, string? Sd = null, string? Observaciones = null);
public record EquipoATraspasar(long DispositivoId, long AsignacionId, long[]? LineasEnEquipoPropio = null);
public record LineaATraspasar(long LineaId, long AsignacionId);
public record SolicitudTraspaso(DateTimeOffset Fecha, EquipoATraspasar? Equipo = null, LineaATraspasar? Linea = null,
    long? DestinatarioId = null, string? DestinatarioExterno = null, string? Sd = null, string? Observaciones = null);
public record FiltroResoluciones(Guid? OperacionId = null, long? DispositivoId = null, long? LineaId = null,
    string? Sd = null, int Pagina = 1, int Tamano = 25);
public record DevolucionDto(long Id, Guid OperacionId, long DispositivoId, long AsignacionId, DateTime FechaDevolucion,
    string? Sd, string Motivo, DestinoDevolucion Destino, CondicionStock CondicionStock, string? CondicionFisica,
    UsoEquipo? UsoPermitido, string? Observaciones);
public record IncidenteDto(long Id, Guid OperacionId, long DispositivoId, long AsignacionId, TipoIncidente Tipo,
    DateTime FechaRegistro, DateTime? FechaIncidente, string? Sd, string? Observaciones,
    DateTime? FechaRecuperacion, string? SdRecuperacion, string? ObservacionesRecuperacion);
public record TraspasoDto(long Id, Guid OperacionId, long? DispositivoId, long? LineaId, long AsignacionId,
    DateTime Fecha, string? Sd, string? PropietarioAnterior, long? DestinatarioId, string? DestinatarioExterno, string? Observaciones);
