namespace Telefonia.Application.UseCases.Dispositivos.Queries.ConsultarOpcionesAlta;

public sealed class ConsultarOpcionesAltaHandler(
    Permisos permisos, Propietarios propietarios) : IHandler<ConsultarOpcionesAltaQuery, OpcionesAlta>
{
    public async Task<OpcionesAlta> Handle(ConsultarOpcionesAltaQuery m, CancellationToken ct)
    {
        await permisos.InventarioAsync(false, ct);
        return new(propietarios.Nombres, Enum.GetValues<CondicionStock>(),
            Enum.GetValues<UsoEquipo>(), Enum.GetValues<EstadoEquipo>(), Enum.GetValues<Evaluacion>(),
            ["Excelente", "Buena", "Regular", "Dañado"]);
    }
}
