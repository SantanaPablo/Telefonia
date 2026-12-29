namespace Telefonia.Domain.Entidades;

public sealed class AsignacionDispositivo
{
    public long Id { get; set; }
    public long EntregaId { get; set; }
    public Entrega Entrega { get; set; } = null!;
    public long EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
    public long DispositivoId { get; set; }
    public Dispositivo Dispositivo { get; set; } = null!;
    public byte Modalidad { get; set; }
    public DateTime Desde { get; set; }
    public DateTime? Hasta { get; set; }
}
