namespace Telefonia.Application.Rules.Lineas;

public record DatosPrestador(string Nombre);
public record DatosPlan(long PrestadorId, string NombreServicio);
public record BusquedaEmpleados(string? Texto = null, bool? Activo = null, int Pagina = 1, int Tamano = 25);
public record AltaLinea(string Numero, EstadoServicio EstadoServicio, DateTimeOffset? FechaEfectiva = null,
    long? PlanId = null, long? EmpleadoId = null, DestinoUso? Uso = null);
public record CambioEstadoLinea(EstadoServicio EstadoServicio);
public record CambioPlan(long PlanId, DateTimeOffset FechaEfectiva, long? LineaPlanId = null);
public record CambioUso(DateTimeOffset FechaEfectiva, long? UsoId = null, DestinoUso? Destino = null);
public record AsignacionSolicitada(long EmpleadoId, DateTimeOffset FechaEfectiva, long? AsignacionId = null, ResolucionUso? Uso = null);
public record DesasignacionSolicitada(long AsignacionId, DateTimeOffset FechaEfectiva, ResolucionUso? Uso = null);
