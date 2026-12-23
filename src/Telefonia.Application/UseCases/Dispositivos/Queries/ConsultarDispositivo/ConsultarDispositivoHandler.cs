namespace Telefonia.Application.UseCases.Dispositivos.Queries.ConsultarDispositivo;

public sealed class ConsultarDispositivoHandler(
    Permisos permisos,
    IInventarioLectura lectura) : IHandler<ConsultarDispositivoQuery, FichaEquipo>
{
    public async Task<FichaEquipo> Handle(ConsultarDispositivoQuery m, CancellationToken ct)
    {
        var actor = await permisos.InventarioAsync(false, ct);
        var equipo = await lectura.BuscarAsync(m.Id, null, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Equipo inexistente.");
        return Disponibilidad.Ficha(equipo, actor);
    }
}
