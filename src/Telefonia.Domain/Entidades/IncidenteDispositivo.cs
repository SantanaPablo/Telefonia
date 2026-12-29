namespace Telefonia.Domain.Entidades;

public sealed class IncidenteDispositivo
{
    public long Id { get; set; }
    public Guid OperacionId { get; set; }
    public long UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Sd { get; set; }
    public string? Observaciones { get; set; }
    public long DispositivoId { get; set; }
    public long AsignacionId { get; set; }
    public byte Tipo { get; set; }
    public DateTime? FechaIncidente { get; set; }
    public Guid? OperacionRecuperacionId { get; set; }
    public DateTime? FechaRecuperacion { get; set; }
    public long? RecuperadoPorId { get; set; }
    public string? SdRecuperacion { get; set; }
    public string? ObservacionesRecuperacion { get; set; }
}
