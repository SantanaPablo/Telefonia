using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Planes.Commands.EditarPlan;

public record EditarPlanCommand(long Id, DatosPlan Datos, string? Clave) : IEscritura;

public sealed class EditarPlanHandler(Permisos permisos, IPlanServicioRepository planes, IPrestadorRepository prestadores,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<EditarPlanCommand>(permisos, unidad, auditoria, reloj, "Planes", "EditarPlan")
{
    protected override async Task Aplicar(EditarPlanCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos with { NombreServicio = Fichas.Requerido(m.Datos.NombreServicio) };
        if (await prestadores.BuscarAsync(d.PrestadorId, ct) == null) throw Falta("el prestador");
        var entidad = await planes.BuscarAsync(m.Id, ct) ?? throw Falta("el plan");
        a.Plan = entidad;
        a.Detallar("PrestadorId", entidad.PrestadorId, d.PrestadorId);
        a.Detallar("NombreServicio", entidad.NombreServicio, d.NombreServicio);
        entidad.PrestadorId = d.PrestadorId;
        entidad.NombreServicio = d.NombreServicio;
    }
}
