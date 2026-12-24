namespace Telefonia.Domain.Entidades;

public sealed class LineaPlan
{
    public long Id { get; set; }
    public long LineaId { get; set; }
    public DateTime Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public long PlanId { get; set; }
    public PlanServicio Plan { get; set; } = null!;
}
