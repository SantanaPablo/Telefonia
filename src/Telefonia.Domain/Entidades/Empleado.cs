namespace Telefonia.Domain.Entidades;

public sealed class Empleado
{
    public long Id { get; set; }
    public string Legajo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public string? Correo { get; set; }
    public bool Activo { get; set; }
    public string? Cargo { get; set; }
    public string? Sector { get; set; }
    public string? Base { get; set; }
    public string? Gerencia { get; set; }
    public string? Cabecera { get; set; }
}
