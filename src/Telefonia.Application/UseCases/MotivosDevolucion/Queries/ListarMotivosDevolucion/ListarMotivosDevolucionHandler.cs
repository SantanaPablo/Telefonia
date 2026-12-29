using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.MotivosDevolucion.Queries.ListarMotivosDevolucion;

public record ListarMotivosDevolucionQuery();

public sealed class ListarMotivosDevolucionHandler(Permisos permisos, IMotivoDevolucionRepository motivos)
    : IHandler<ListarMotivosDevolucionQuery, List<MotivoDto>>
{
    public async Task<List<MotivoDto>> Handle(ListarMotivosDevolucionQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(false, ct);
        return (await motivos.ListarAsync(ct)).Select(x => new MotivoDto(x.Id, x.Nombre)).ToList();
    }
}
