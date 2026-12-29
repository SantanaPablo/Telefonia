namespace Telefonia.Domain.Entidades;

public sealed class Auditoria
{
    public long Id { get; set; }
    public long? MotivoDevolucionId { get; set; }
    public MotivoDevolucion? MotivoDevolucion { get; set; }
    public long? EntregaId { get; set; }
    public Entrega? Entrega { get; set; }
    public Guid OperacionId { get; set; }
    public long? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime RegistradoUtc { get; set; }
    public string Modulo { get; set; } = null!;
    public string Accion { get; set; } = null!;
    public long? CuentaId { get; set; }
    public string? ClaveReintento { get; set; }
    public string? Huella { get; set; }
    public long? EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public long? PrestadorId { get; set; }
    public Prestador? Prestador { get; set; }
    public long? PlanId { get; set; }
    public PlanServicio? Plan { get; set; }
    public long? LineaId { get; set; }
    public Linea? Linea { get; set; }
    public Usuario? Cuenta { get; set; }
    public long? MarcaId { get; set; }
    public Marca? Marca { get; set; }
    public long? ModeloId { get; set; }
    public Modelo? Modelo { get; set; }
    public long? DispositivoId { get; set; }
    public Dispositivo? Dispositivo { get; set; }
    public List<AuditoriaDetalle> Detalles { get; set; } = [];
}
