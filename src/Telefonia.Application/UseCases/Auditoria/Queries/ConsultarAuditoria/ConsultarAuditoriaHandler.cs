namespace Telefonia.Application.UseCases.Auditoria.Queries.ConsultarAuditoria;

public sealed class ConsultarAuditoriaHandler(
    Permisos permisos,
    IConsultas lectura) : IHandler<ConsultarAuditoriaQuery, List<Cambio>>
{
    public async Task<List<Cambio>> Handle(ConsultarAuditoriaQuery m, CancellationToken ct)
    {
        await permisos.ExigirAsync(true, ct);
        return await lectura.CambiosAsync(m.Desde, m.Hasta, m.Operador, m.Legajo, m.Modulo, m.Accion, m.Referencia, ct);
    }
}
