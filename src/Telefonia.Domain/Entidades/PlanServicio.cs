namespace Telefonia.Domain.Entidades;

public sealed class PlanServicio
{
    public long Id { get; set; }
    public long PrestadorId { get; set; }
    public Prestador Prestador { get; set; } = null!;
    public string NombreServicio { get; set; } = null!;
}
