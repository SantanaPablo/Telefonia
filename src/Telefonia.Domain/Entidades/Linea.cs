namespace Telefonia.Domain.Entidades;

public sealed class Linea
{
    public long Id { get; set; }
    public string Numero { get; set; } = null!;
    public DateTime? TransferidaUtc { get; set; }
    public byte EstadoServicio { get; set; }
    public List<LineaPlan> Planes { get; set; } = [];
    public List<AsignacionLinea> Asignaciones { get; set; } = [];
    public List<UsoLineaEquipo> Usos { get; set; } = [];
}
