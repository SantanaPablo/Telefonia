namespace Telefonia.Application.Interfaces;

public interface IHandler<in T, R> { Task<R> Handle(T mensaje, CancellationToken ct); }
public interface IActor { Guid SesionId { get; } }
public interface IIdentidad
{
    string CrearHash(Usuario usuario, string clave);
    bool Verificar(Usuario usuario, string clave);
}

public sealed class Politica
{
    public int InactividadMinutos { get; init; }
    public int DuracionHoras { get; init; }

    public int Intentos { get; init; }
    public int BloqueoMinutos { get; init; }
    public int MinimoClave { get; init; }
}
public enum Motivo { Invalido, SinSesion, Denegado, Inexistente, Conflicto }
public sealed class Rechazo(Motivo motivo, string mensaje) : Exception(mensaje)
{
    public Motivo Motivo { get; } = motivo;
}
