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
    public long Referencia { get; set; }
    public Usuario Cuenta { get; set; } = null!;
    public List<AuditoriaDetalle> Detalles { get; set; } = [];
}
