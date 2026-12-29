namespace Telefonia.Application.UseCases.Dispositivos.Queries.RevisarAltaDispositivos;

public sealed class RevisarAltaDispositivosHandler(
    Permisos permisos,
    Propietarios propietarios,
    IModeloRepository modelos,
    IDispositivoRepository equipos) : IHandler<RevisarAltaDispositivosQuery, RevisionLote>
{
    public async Task<RevisionLote> Handle(RevisarAltaDispositivosQuery m, CancellationToken ct)
    {
        await permisos.InventarioAsync(true, ct);
        Identificacion.ValidarFilas(m.Filas);
        var catalogo = new Dictionary<long, Modelo>();
        foreach (var id in m.Filas.Select(f => f.ModeloId).Distinct())
            if (await modelos.BuscarAsync(id, ct) is { } modelo) catalogo.Add(id, modelo);
        var ocupados = await equipos.OcupadosAsync(Identificacion.Numeros(m.Filas), ct);
        var revision = Identificacion.Revisar(m.Filas, catalogo.Keys, ocupados, propietarios.Nombres);
        return revision;
    }
}
