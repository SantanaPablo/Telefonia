using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Commands.DesactivarEmpleado;

public record DesactivarEmpleadoCommand(long Id, string? Clave) : IEscritura;

public sealed class DesactivarEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados, ILineaRepository lineas,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<DesactivarEmpleadoCommand>(permisos, unidad, auditoria, reloj, "Empleados", "DesactivarEmpleado")
{
    protected override async Task Aplicar(DesactivarEmpleadoCommand m, RegistroCambio a, CancellationToken ct)
    {
        var empleado = await empleados.BuscarAsync(m.Id, ct) ?? throw Falta("el empleado");
        if (!empleado.Activo) throw Conflicto("El empleado ya está inactivo.");
        if (await lineas.TieneAsignacionesAsync(m.Id, a.RegistradoUtc, ct))
            throw Conflicto("El empleado conserva líneas asignadas.");
        a.Empleado = empleado;
        a.Detallar("Activo", true, false);
        empleado.Activo = false;
    }
}
