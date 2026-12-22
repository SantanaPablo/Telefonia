namespace Telefonia.Domain.Entidades;

public sealed class Sesion
{
    public Guid Id { get; set; }
    public long UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public DateTime InicioUtc { get; set; }
    public DateTime ActividadUtc { get; set; }
    public bool Revocada { get; set; }
}
