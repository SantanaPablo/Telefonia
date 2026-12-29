namespace Telefonia.Domain.Entidades;

public sealed class Devolucion
{
    public long Id { get; set; }
    public Guid OperacionId { get; set; }
    public long UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Sd { get; set; }
    public string? Observaciones { get; set; }
    public long DispositivoId { get; set; }
    public long AsignacionId { get; set; }
    public long MotivoId { get; set; }
    public string Motivo { get; set; } = null!;
    public byte Destino { get; set; }
    public byte CondicionStock { get; set; }
    public string? CondicionFisica { get; set; }
    public byte? UsoPermitido { get; set; }
}
