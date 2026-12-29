namespace Telefonia.Application.Rules.Entregas;

public record Salida(long EmpleadoId, Modalidad Modalidad, DateTimeOffset FechaSalida,
    long? DispositivoId = null, string? Imei = null, string? Sd = null, long? LineaId = null,
    long? UsoAnteriorId = null, long? AnteriorId = null, long? ReceptorId = null, string? ReceptorExterno = null,
    string? Notas = null, MedioEntrega Medio = MedioEntrega.EnMano, string? Guia = null, long? Version = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    Devoluciones.DatosDevolucion? DevolucionAnterior = null);
public record LoteEntregas(int Cantidad, List<Salida> Filas);
public record Recepcion(DateTimeOffset FechaRecepcion, long? ReceptorId = null, string? ReceptorExterno = null);
public record RevisionEntrega(int Fila, FichaEquipo? Equipo, List<string> Errores);
public record RevisionEntregas(bool Valido, List<RevisionEntrega> Filas);
public record ReferenciaEntrega(int Fila, long EntregaId, long DispositivoId, long? AnteriorId,
    EstadoEquipo Estado, bool AnteriorPendiente);
public record ResultadoEntregas(Guid OperacionId, List<ReferenciaEntrega> Filas);
public record EquipoEmpleado(long AsignacionId, long EntregaId, long DispositivoId, string Imei,
    Modalidad Modalidad, DateTime Desde, DateTime? Hasta, bool PendienteDevolucion);
public record EntregaDto(long EntregaId, Guid OperacionId, int Fila, long DispositivoId, string ImeiPrincipal,
    string? ImeiSecundario, long EmpleadoId, string Legajo, string Destinatario, long? LineaId, string? Numero,
    long? AnteriorId, string? ImeiAnterior, string? Sd, DateTime FechaSalida, DateTime? FechaRecepcion,
    MedioEntrega Medio, Modalidad Modalidad, CondicionStock CondicionStock, string? CondicionFisica,
    long? ReceptorId, string? Receptor, string? Guia, string? Notas, long? OperadorId, long? RecibidoPorId,
    long? AsignacionId, string? Pendiente);
