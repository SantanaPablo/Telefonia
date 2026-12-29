namespace Telefonia.Domain.Entidades;

public sealed class UsoLineaEquipo
{
    public long Id { get; set; }
    public long LineaId { get; set; }
    public Linea Linea { get; set; } = null!;
    public DateTime Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public long? DispositivoId { get; set; }
    public Dispositivo? Dispositivo { get; set; }
    public bool EsEquipoPropio { get; set; }
    public string? DescripcionEquipoPropio { get; set; }
}
