using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Queries.ConsultarEntrega;

public record ConsultarEntregaQuery(long Datos);

public sealed class ConsultarEntregaHandler(Permisos permisos, IEntregaRepository entregas)
    : IHandler<ConsultarEntregaQuery, EntregaDto>
{
    public async Task<EntregaDto> Handle(ConsultarEntregaQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var e = await entregas.DetalleAsync(m.Datos, ct) ?? throw Vigencias.Falta("la entrega");
        var pendientes = await entregas.PendientesAsync([e.DispositivoId], ct);
        return ReglasEntrega.Proyectar(e, actor, pendientes.Contains(e.DispositivoId));
    }
}
