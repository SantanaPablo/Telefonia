using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.CambiarPlan;

public record CambiarPlanCommand(long Id, CambioPlan Datos, string? Clave) : IEscritura;

public sealed class CambiarPlanHandler(Permisos permisos, ILineaRepository lineas, IPlanServicioRepository planes,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<CambiarPlanCommand>(permisos, unidad, auditoria, reloj, "Lineas", "CambiarPlan")
{
    protected override async Task Aplicar(CambiarPlanCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        var linea = await lineas.BuscarAsync(m.Id, ct) ?? throw Falta("la línea");
        ExigirCorporativa(linea);
        a.Linea = linea;
        var fecha = Instante(d.FechaEfectiva);
        a.Detallar("FechaEfectiva", null, fecha);
        if (await planes.BuscarAsync(d.PlanId, ct) == null) throw Falta("el plan");
        var anterior = linea.Planes.SingleOrDefault(x => x.Hasta == null);
        if (d.LineaPlanId.HasValue && anterior?.Id != d.LineaPlanId) throw Conflicto("El plan cambió.");
        if (anterior != null)
        {
            ValidarCierre(anterior.Desde, fecha);
            anterior.Hasta = fecha;
        }
        ValidarInicio(linea.Planes.Select(x => x.Hasta), fecha);
        linea.Planes.Add(new() { PlanId = d.PlanId, Desde = fecha });
        a.Detallar("PlanId", anterior?.PlanId, d.PlanId);
    }
}
