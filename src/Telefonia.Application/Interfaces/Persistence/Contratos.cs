namespace Telefonia.Application.Interfaces.Persistence;

public interface IUnitOfWork
{
    Task IniciarAsync(CancellationToken ct);
    Task ConfirmarAsync(CancellationToken ct);
}

public interface IUsuarioRepository
{
    Task<bool> HayCuentasAsync(CancellationToken ct);
    Task<Usuario?> BuscarAsync(long id, CancellationToken ct);
    Task<Usuario?> PorLegajoAsync(string legajo, CancellationToken ct);
    Task<bool> DuplicadoAsync(string legajo, string correo, long excepto, CancellationToken ct);
    Task<int> AdministradoresAsync(CancellationToken ct);
    void Agregar(Usuario usuario);
}

public interface IRolRepository
{
    Task<Rol?> BuscarAsync(string nombre, CancellationToken ct);
}

public interface ISesionRepository
{
    void Agregar(Sesion sesion);
    Task<Sesion?> BuscarAsync(Guid id, CancellationToken ct);
    Task RevocarAsync(long usuarioId, CancellationToken ct);
}

public interface IAuditoriaRepository
{
    void Agregar(Auditoria cambio);
    Task<Auditoria?> ReintentoAsync(long usuarioId, string clave, CancellationToken ct);
}
public interface IEventoAccesoRepository { void Agregar(EventoAcceso evento); }

public record Ficha(long Id, string Legajo, string Nombre, string Correo, string Rol, bool Activo);
public record Detalle(string Campo, string? Antes, string? Despues);
public record Cambio(Guid OperacionId, long? UsuarioId, DateTime RegistradoUtc, string Modulo, string Accion, string Entidad, long Referencia, List<Detalle> Detalles);
public record AccesoDto(long? UsuarioId, DateTime RegistradoUtc, string Evento, string Resultado);

public interface IConsultas
{
    Task<List<Ficha>> UsuariosAsync(long? id, string? buscar, bool? activo, CancellationToken ct);
    Task<List<Cambio>> CambiosAsync(DateTime? desde, DateTime? hasta, long? operador, string? legajo, string? modulo, string? accion, long? referencia, CancellationToken ct);
    Task<List<AccesoDto>> AccesosAsync(DateTime? desde, DateTime? hasta, long? cuenta, string? resultado, CancellationToken ct);
}
