namespace Telefonia.Domain.Entidades;

public sealed class Entrega
{
    public long Id { get; set; }
    public Guid OperacionId { get; set; }
    public int Fila { get; set; }
    public long EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
    public long DispositivoId { get; set; }
    public Dispositivo Dispositivo { get; set; } = null!;
    public long? AsignacionAnteriorId { get; set; }
    public long? AnteriorId { get; set; }
    public Dispositivo? Anterior { get; set; }
    public long? LineaId { get; set; }
    public Linea? Linea { get; set; }
    public long? UsoAnteriorId { get; set; }
    public long UsuarioId { get; set; }
    public string? Sd { get; set; }
    public DateTime FechaSalida { get; set; }
    public byte Medio { get; set; }
    public byte Modalidad { get; set; }
    public byte CondicionStock { get; set; }
    public string? CondicionFisica { get; set; }
    public long? ReceptorId { get; set; }
    public Empleado? Receptor { get; set; }
    public string? ReceptorExterno { get; set; }
    public string? Guia { get; set; }
    public string? Notas { get; set; }
    public DateTime? FechaRecepcion { get; set; }
    public long? RecibidoPorId { get; set; }
    public AsignacionDispositivo? Asignacion { get; set; }
}
