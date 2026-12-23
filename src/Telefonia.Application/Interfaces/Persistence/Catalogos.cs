namespace Telefonia.Application.Interfaces.Persistence;

public record MarcaDto(long Id, string Nombre);
public record ModeloDto(long Id, long MarcaId, string Marca, string Nombre, string Grupo);

public interface IMarcaRepository
{
    Task<Marca?> BuscarAsync(long id, CancellationToken ct);
    Task<List<MarcaDto>> ListarAsync(CancellationToken ct);
    void Agregar(Marca marca);
}

public interface IModeloRepository
{
    Task<Modelo?> BuscarAsync(long id, CancellationToken ct);
    Task<List<ModeloDto>> ListarAsync(long? marcaId, CancellationToken ct);
    void Agregar(Modelo modelo);
}
