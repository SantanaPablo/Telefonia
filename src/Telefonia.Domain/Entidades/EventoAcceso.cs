namespace Telefonia.Domain.Entidades;

public sealed class EventoAcceso
{
    public long Id { get; set; }
    public long? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime RegistradoUtc { get; set; }
    public string Evento { get; set; } = null!;
    public string Resultado { get; set; } = null!;
}
