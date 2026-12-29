namespace Telefonia.Domain.Entidades;

public sealed class Movimiento
{
    public long Id { get; set; }
    public string? Sd { get; set; }
    public long? EntregaId { get; set; }
    public Entrega? Entrega { get; set; }
    public long DispositivoId { get; set; }
    public Dispositivo Dispositivo { get; set; } = null!;
    public Guid OperacionId { get; set; }
    public long UsuarioId { get; set; }
    public DateTime FechaUtc { get; set; }
    public string Tipo { get; set; } = null!;
    public string? Motivo { get; set; }
    public byte? EstadoAnterior { get; set; }
    public byte EstadoNuevo { get; set; }
    public int Fila { get; set; }
    public string? ClaveReintento { get; set; }
    public string? Huella { get; set; }
}
