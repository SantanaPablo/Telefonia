namespace Telefonia.Domain.Entidades;

public sealed class Modelo
{
    public long Id { get; set; }
    public long MarcaId { get; set; }
    public Marca Marca { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Grupo { get; set; } = null!;
}
