namespace Telefonia.Application.Interfaces.Persistence;

public enum EstadoServicio : byte { Activa = 1, Suspendida = 2, Baja = 3 }
public record FiltroLineas(int Pagina = 1, int Tamano = 25, string? Numero = null, long? EmpleadoId = null,
    bool? Asignada = null, EstadoServicio? Estado = null, DateTimeOffset? Fecha = null);
public record Pagina<T>(int NumeroPagina, int Tamano, int Total, List<T> Elementos)
{
    public Pagina<R> Proyectar<R>(Func<T, R> convertir) => new(NumeroPagina, Tamano, Total, Elementos.Select(convertir).ToList());
}

public record LineaEmpleado(long LineaId, string Numero, long AsignacionId, DateTime Desde, DateTime? Hasta);

public interface IEmpleadoRepository
{
    Task<List<LineaEmpleado>> HistorialAsync(long empleadoId, CancellationToken ct);
    void Agregar(Empleado entidad);
    Task<Empleado?> BuscarAsync(long id, CancellationToken ct);
    Task<bool> ExisteLegajoAsync(string legajo, long excepto, CancellationToken ct);
    Task<Pagina<Empleado>> BuscarAsync(string texto, bool? activo, int pagina, int tamano, CancellationToken ct);
}

public interface IPrestadorRepository
{
    void Agregar(Prestador entidad);
    Task<Prestador?> BuscarAsync(long id, CancellationToken ct);
    Task<Pagina<Prestador>> ListarAsync(int pagina, int tamano, CancellationToken ct);
}

public interface IPlanServicioRepository
{
    void Agregar(PlanServicio entidad);
    Task<PlanServicio?> BuscarAsync(long id, CancellationToken ct);
    Task<Pagina<PlanServicio>> ListarAsync(long? prestadorId, int pagina, int tamano, CancellationToken ct);
}

public interface ILineaRepository
{
    void Agregar(Linea entidad);
    Task<bool> ExisteNumeroAsync(string numero, CancellationToken ct);
    Task<bool> TieneAsignacionesAsync(long empleadoId, DateTime fecha, CancellationToken ct);
    Task<Linea?> BuscarAsync(long id, CancellationToken ct);
    Task<Linea?> ConsultarAsync(long id, CancellationToken ct);
    Task<Pagina<Linea>> ListarAsync(FiltroLineas filtro, DateTime fecha, CancellationToken ct);
}
