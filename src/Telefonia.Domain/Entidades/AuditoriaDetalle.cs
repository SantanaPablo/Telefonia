namespace Telefonia.Domain.Entidades;

public sealed class AuditoriaDetalle
{
    public long Id { get; set; }
    public long AuditoriaId { get; set; }
    public string Campo { get; set; } = null!;
    public string? Antes { get; set; }
    public string? Despues { get; set; }
}
