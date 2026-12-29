namespace Telefonia.Application.UseCases.Historial.Queries.ConsultarHistorial;

public sealed class ConsultarHistorialHandler(
    Permisos permisos,
    IInventarioLectura lectura) : IHandler<ConsultarHistorialQuery, List<MovimientoDto>>
{
    public async Task<List<MovimientoDto>> Handle(ConsultarHistorialQuery m, CancellationToken ct)
    {
        var actor = await permisos.InventarioAsync(false, ct);
        var movimientos = await lectura.HistorialAsync(m.Id, ct);
        if (movimientos.Count == 0 && await lectura.BuscarAsync(m.Id, null, ct) == null)
            throw new Rechazo(Motivo.Inexistente, "Equipo inexistente.");
        return movimientos.Select(x => Disponibilidad.Historial(x, actor)).ToList();
    }
}
