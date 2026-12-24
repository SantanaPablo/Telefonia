using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Planes.Commands.RegistrarPlan;

public record RegistrarPlanCommand(DatosPlan Datos, string? Clave) : IEscritura;

public sealed class RegistrarPlanHandler(Permisos permisos, IPlanServicioRepository planes, IPrestadorRepository prestadores,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarPlanCommand>(permisos, unidad, auditoria, reloj, "Planes", "RegistrarPlan")
{
    protected override async Task Aplicar(RegistrarPlanCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos with { NombreServicio = Fichas.Requerido(m.Datos.NombreServicio) };
        if (await prestadores.BuscarAsync(d.PrestadorId, ct) == null) throw Falta("el prestador");
        var entidad = new PlanServicio();
        a.Plan = entidad;
        a.Detallar("PrestadorId", null, d.PrestadorId);
        a.Detallar("NombreServicio", null, d.NombreServicio);
        entidad.PrestadorId = d.PrestadorId;
        entidad.NombreServicio = d.NombreServicio;
        planes.Agregar(entidad);
    }
}
