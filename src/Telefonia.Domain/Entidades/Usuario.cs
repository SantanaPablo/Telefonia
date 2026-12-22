namespace Telefonia.Domain.Entidades;

public sealed class Usuario
{
    public long Id { get; set; }
    public string Legajo { get; set; } = null!;
    public string LegajoNormalizado { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string CorreoNormalizado { get; set; } = null!;
    public long RolId { get; set; }
    public Rol Rol { get; set; } = null!;
    public bool Activo { get; set; }

    public string? PasswordHash { get; set; }
    public int Fallos { get; set; }
    public DateTime? BloqueoHasta { get; set; }

}
