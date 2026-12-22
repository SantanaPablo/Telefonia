namespace Telefonia.Application.UseCases.Auditoria.Queries.ConsultarEventosAcceso;

public sealed class ConsultarEventosAccesoHandler(
    Permisos permisos,
    IConsultas lectura) : IHandler<ConsultarEventosAccesoQuery, List<AccesoDto>>
{
    public async Task<List<AccesoDto>> Handle(ConsultarEventosAccesoQuery m, CancellationToken ct)
    {
        await permisos.ExigirAsync(true, ct);
        return await lectura.AccesosAsync(m.Desde, m.Hasta, m.Cuenta, m.Resultado, ct);
    }
}
