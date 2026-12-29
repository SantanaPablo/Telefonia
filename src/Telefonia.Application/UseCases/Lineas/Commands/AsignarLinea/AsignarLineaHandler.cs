using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.AsignarLinea;

public record AsignarLineaCommand(long Id, AsignacionSolicitada Datos, string? Clave) : IEscritura;

public sealed class AsignarLineaHandler(Permisos permisos, ILineaRepository lineas, IEmpleadoRepository empleados,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<AsignarLineaCommand>(permisos, unidad, auditoria, reloj, "Lineas", "AsignarLinea")
{
    protected override async Task Aplicar(AsignarLineaCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        var linea = await lineas.BuscarAsync(m.Id, ct) ?? throw Falta("la línea");
        ExigirCorporativa(linea);
        a.Linea = linea;
        var fecha = Instante(d.FechaEfectiva);
        a.Detallar("FechaEfectiva", null, fecha);
        ValidarTitular(await empleados.BuscarAsync(d.EmpleadoId, ct));
        var anterior = d.AsignacionId.HasValue ? Titular(linea, d.AsignacionId.Value, fecha) : null;
        if (anterior?.EmpleadoId == d.EmpleadoId) throw Conflicto("Ya es titular.");
        if (d.Uso?.Accion == AccionUso.Reemplazar)
            throw new Rechazo(Motivo.Invalido, "Para transferir, confirmá el retiro del uso anterior.");
        var uso = ParaRetirar(linea, d.Uso, fecha);
        if (anterior != null) anterior.Hasta = fecha;
        ValidarInicio(linea.Asignaciones.Select(x => x.Hasta), fecha);
        if (uso != null) uso.Hasta = fecha;
        linea.Asignaciones.Add(new() { EmpleadoId = d.EmpleadoId, Desde = fecha });
        a.Detallar("EmpleadoId", anterior?.EmpleadoId, d.EmpleadoId);
        a.Detallar("UsoId", uso?.Id, null);
    }
}
