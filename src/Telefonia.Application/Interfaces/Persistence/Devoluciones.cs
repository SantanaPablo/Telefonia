namespace Telefonia.Application.Interfaces.Persistence;

public interface IMotivoDevolucionRepository
{
    void Agregar(MotivoDevolucion motivo);
    Task<MotivoDevolucion?> BuscarAsync(long id, CancellationToken ct);
    Task<List<MotivoDevolucion>> ListarAsync(CancellationToken ct);
}

public interface IDevolucionRepository
{
    void Agregar(Devolucion registro);
    Task<List<Devolucion>> ConsultarAsync(Guid? operacion, long? dispositivo, string? sd, CancellationToken ct);
}

public interface IIncidenteRepository
{
    void Agregar(IncidenteDispositivo registro);
    Task<IncidenteDispositivo?> BuscarAsync(long id, CancellationToken ct);
    Task<List<IncidenteDispositivo>> ConsultarAsync(Guid? operacion, long? dispositivo, string? sd, CancellationToken ct);
}

public interface ITraspasoRepository
{
    void Agregar(TraspasoDispositivo registro);
    void Agregar(TraspasoLinea registro);
    Task<List<TraspasoDispositivo>> DispositivosAsync(Guid? operacion, long? id, string? sd, CancellationToken ct);
    Task<List<TraspasoLinea>> LineasAsync(Guid? operacion, long? id, string? sd, CancellationToken ct);
}
