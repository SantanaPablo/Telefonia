namespace Telefonia.API.Contracts;

public record AltaRequest(long ModeloId, string ImeiPrincipal, PropietarioEquipo Propietario,
    CondicionStock CondicionStock, Evaluacion Evaluacion, UsoEquipo? UsoPermitido, string? ImeiSecundario,
    DateOnly? FechaClaro, string? CondicionFisica, string? Observaciones, string? Motivo)
{
    public AltaEquipo Mapear() => new(ModeloId, ImeiPrincipal, Propietario, CondicionStock,
        Evaluacion, UsoPermitido, ImeiSecundario, FechaClaro, CondicionFisica, Observaciones, Motivo);
}

public record FilaAltaRequest(string? ImeiPrincipal, string? ImeiSecundario, DateOnly? FechaClaro,
    string? CondicionFisica, string? Observaciones, string? Motivo, Evaluacion? Evaluacion, UsoEquipo? UsoPermitido);

public record LoteRequest(long ModeloId, PropietarioEquipo Propietario, CondicionStock CondicionStock,
    Evaluacion? Evaluacion, UsoEquipo? UsoPermitido, List<FilaAltaRequest> Filas)
{
    public List<AltaEquipo> Mapear() => Filas.Select(f => new AltaEquipo(ModeloId,
        f?.ImeiPrincipal ?? "", Propietario, CondicionStock, f?.Evaluacion ?? Evaluacion ?? default,
        f?.UsoPermitido ?? UsoPermitido, f?.ImeiSecundario, f?.FechaClaro, f?.CondicionFisica,
        f?.Observaciones, f?.Motivo)).ToList();
}

public record ConfirmarLoteRequest(int Cantidad, LoteRequest Lote);
public record BuscarImeiRequest(string Imei);
public record HabilitacionRequest(long Version, UsoEquipo UsoPermitido, string? Motivo);
public record ObservacionesRequest(long Version, string? Observaciones, string Motivo);
