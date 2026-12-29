namespace Telefonia.Domain.Entidades;

public sealed class TraspasoLinea
{
    public long Id { get; set; }
    public Guid OperacionId { get; set; }
    public long UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Sd { get; set; }
    public string? Observaciones { get; set; }
    public long LineaId { get; set; }
    public long AsignacionId { get; set; }
    public long? DestinatarioId { get; set; }
    public string? DestinatarioExterno { get; set; }
}
