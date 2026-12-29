namespace Telefonia.Application.Interfaces.Persistence;

public record Propietarios(string[] Nombres);
public enum CondicionStock : byte { Nuevo = 1, Usado = 2, Reacondicionado = 3 }
public enum UsoEquipo : byte { Permanente = 1, SoloMuleto = 2, Ambos = 3 }
public enum EstadoEquipo : byte { Disponible = 1, EnRevision = 2, Asignado = 3, EnTransito = 4, EnReparacion = 5, PendienteScrap = 6, Robado = 7, Extraviado = 8, Transferido = 9 }
public enum Evaluacion : byte { Apto = 1, EnRevision = 2 }
public enum Modalidad : byte { Entrega = 1, Prestamo = 2 }

public record AltaEquipo(long ModeloId, string ImeiPrincipal, string Propietario,
    CondicionStock CondicionStock, Evaluacion Evaluacion, UsoEquipo? UsoPermitido = null,
    string? ImeiSecundario = null, DateOnly? FechaClaro = null, string? CondicionFisica = null,
    string? Observaciones = null, string? Motivo = null);

public record RevisionFila(int Fila, string? ImeiPrincipal, string? ImeiSecundario, List<string> Errores);
public record RevisionLote(bool Valido, List<RevisionFila> Filas);
public record FichaEquipo(long DispositivoId, ModeloDto Modelo, string ImeiPrincipal, string? ImeiSecundario,
    string Propietario, DateOnly? FechaClaro, CondicionStock CondicionStock, string? CondicionFisica,
    UsoEquipo? UsoPermitido, EstadoEquipo EstadoOperativo, string? Observaciones, string? MotivoDisponibilidad,
    long Version, bool AdmiteEntrega, bool AdmitePrestamo, string[] Acciones,
    long? ResponsableId = null, string? Responsable = null, Modalidad? ModalidadActual = null,
    string[]? LineasActuales = null, bool Prestado = false, long? TitularParticularId = null, string? TitularExterno = null, string? PropietarioAnterior = null);
public record MovimientoDto(long MovimientoId, Guid OperacionId, DateTime FechaUtc, string Tipo,
    string? Motivo, EstadoEquipo? EstadoAnterior, EstadoEquipo EstadoNuevo,
    long? EntregaId = null, string? Sd = null, long? EmpleadoId = null, string? Numero = null,
    Modalidad? Modalidad = null, long? OperadorId = null, string[]? LineasEnUso = null);
public record ResultadoEquipo(int Fila, FichaEquipo Ficha, MovimientoDto Movimiento);
public record ResultadoLote(Guid OperacionId, List<ResultadoEquipo> Filas);
public record PaginaEquipos(int Pagina, int Tamano, int Total, List<FichaEquipo> Equipos);
public record FiltroInventario(int Pagina = 1, int Tamano = 25, string? Imei = null, long? MarcaId = null,
    long? ModeloId = null, string? Grupo = null, string? Propietario = null,
    CondicionStock? CondicionStock = null, UsoEquipo? UsoPermitido = null, EstadoEquipo? Estado = null);

public interface IDispositivoRepository
{
    void Agregar(Dispositivo dispositivo);
    Task<Dispositivo?> ParaActualizarAsync(long id, CancellationToken ct);
    Task<HashSet<string>> OcupadosAsync(string[] imeis, CancellationToken ct);
    Task<List<Movimiento>> ReintentoAsync(long usuarioId, string clave, CancellationToken ct);
}

public interface IInventarioLectura
{
    Task<Dispositivo?> BuscarAsync(long? id, string? imei, CancellationToken ct);
    Task<(int Total, List<Dispositivo> Filas)> ListarAsync(FiltroInventario filtro, byte[]? usosDisponibles, CancellationToken ct);
    Task<List<Movimiento>> HistorialAsync(long id, CancellationToken ct);
}
