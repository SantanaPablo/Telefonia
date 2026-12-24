using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Queries.ConsultarHistorialLinea;

public record ConsultarHistorialLineaQuery(long Id);

public sealed class ConsultarHistorialLineaHandler(Permisos permisos, ILineaRepository lineas)
    : IHandler<ConsultarHistorialLineaQuery, HistorialLinea>
{
    public async Task<HistorialLinea> Handle(ConsultarHistorialLineaQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        return Fichas.Historial(await lineas.ConsultarAsync(m.Id, ct) ?? throw Falta("la línea"), actor);
    }
}
