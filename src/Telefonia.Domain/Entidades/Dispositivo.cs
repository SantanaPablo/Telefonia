namespace Telefonia.Domain.Entidades;

public sealed class Dispositivo
{
    public long Id { get; set; }
    public List<AsignacionDispositivo> Asignaciones { get; set; } = [];
    public List<UsoLineaEquipo> Usos { get; set; } = [];
    public long ModeloId { get; set; }
    public Modelo Modelo { get; set; } = null!;
    public string ImeiPrincipal { get; set; } = null!;
    public string? ImeiSecundario { get; set; }
    public byte Propietario { get; set; }
    public DateOnly? FechaClaro { get; set; }
    public byte CondicionStock { get; set; }
    public string? CondicionFisica { get; set; }
    public byte EstadoOperativo { get; set; }
    public byte? UsoPermitido { get; set; }
    public string? Observaciones { get; set; }
    public long Version { get; set; }
    public List<Movimiento> Movimientos { get; set; } = [];
}
