namespace Telefonia.Domain.Entidades;

public sealed class AsignacionLinea
{
    public long Id { get; set; }
    public long LineaId { get; set; }
    public DateTime Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public long EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
}
