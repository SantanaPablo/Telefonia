namespace Telefonia.Application.Interfaces.Persistence;

public enum MedioEntrega : byte { EnMano = 1, CorreoInterno = 2, JetPaq = 3 }
public record FiltroEntregas(int Pagina = 1, int Tamano = 25, string? Sd = null, string? Legajo = null,
    string? Numero = null, string? Imei = null, long? EmpleadoId = null, long? DispositivoId = null,
    MedioEntrega? Medio = null, DateTimeOffset? Desde = null, DateTimeOffset? Hasta = null, bool Pendientes = false, bool SoloDevoluciones = false);

public interface IEntregaRepository
{
    Task<HashSet<long>> PendientesAsync(long[] ids, CancellationToken ct);
    void Agregar(Entrega entrega);
    Task<Dispositivo?> EquipoAsync(long? id, string? imei, CancellationToken ct);
    Task<Entrega?> ParaRecibirAsync(long id, CancellationToken ct);
    Task<List<Entrega>> OperacionAsync(Guid operacion, CancellationToken ct);
    Task<Entrega?> DetalleAsync(long id, CancellationToken ct);
    Task<Pagina<Entrega>> ListarAsync(FiltroEntregas filtro, CancellationToken ct);
    Task<List<AsignacionDispositivo>> HistorialAsync(long empleadoId, CancellationToken ct);
    Task<bool> TieneRecambioAsync(long asignacionId, CancellationToken ct);
}
