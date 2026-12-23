namespace Telefonia.Application.UseCases.Dispositivos.Queries.ObtenerDispositivoPorImei;

public sealed class ObtenerDispositivoPorImeiHandler(
    Permisos permisos,
    IInventarioLectura lectura) : IHandler<ObtenerDispositivoPorImeiQuery, FichaEquipo>
{
    public async Task<FichaEquipo> Handle(ObtenerDispositivoPorImeiQuery m, CancellationToken ct)
    {
        var actor = await permisos.InventarioAsync(false, ct);
        Identificacion.Validar(m.Imei);
        var equipo = await lectura.BuscarAsync(null, m.Imei, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Equipo inexistente.");
        return Disponibilidad.Ficha(equipo, actor);
    }
}
