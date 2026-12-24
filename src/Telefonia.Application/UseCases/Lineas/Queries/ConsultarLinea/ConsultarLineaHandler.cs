using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Queries.ConsultarLinea;

public record ConsultarLineaQuery(long Id, DateTimeOffset? Fecha);

public sealed class ConsultarLineaHandler(Permisos permisos, ILineaRepository lineas, TimeProvider reloj)
    : IHandler<ConsultarLineaQuery, LineaDto>
{
    public async Task<LineaDto> Handle(ConsultarLineaQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        var linea = await lineas.ConsultarAsync(m.Id, ct) ?? throw Falta("la línea");
        return Fichas.Linea(linea, actor, Instante(m.Fecha ?? reloj.GetUtcNow()));
    }
}
