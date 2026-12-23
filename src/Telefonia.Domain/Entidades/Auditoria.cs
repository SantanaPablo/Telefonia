namespace Telefonia.Domain.Entidades;

public sealed class Auditoria
{
    public long Id { get; set; }
    public Guid OperacionId { get; set; }
    public long? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime RegistradoUtc { get; set; }
    public string Modulo { get; set; } = null!;
    public string Accion { get; set; } = null!;
    public long? CuentaId { get; set; }
    public Usuario? Cuenta { get; set; }
    public long? MarcaId { get; set; }
    public Marca? Marca { get; set; }
    public long? ModeloId { get; set; }
    public Modelo? Modelo { get; set; }
    public long? DispositivoId { get; set; }
    public Dispositivo? Dispositivo { get; set; }
    public List<AuditoriaDetalle> Detalles { get; set; } = [];
}
