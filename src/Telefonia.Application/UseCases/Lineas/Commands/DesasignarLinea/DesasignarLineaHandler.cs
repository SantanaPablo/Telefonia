using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.DesasignarLinea;

public record DesasignarLineaCommand(long Id, DesasignacionSolicitada Datos, string? Clave) : IEscritura;
public record DesasignacionConfirmada(long Id, Guid OperacionId, string Numero, long AsignacionId,
    DateTime Hasta, long? DispositivoId, long? LineaNuevaId);

public sealed class DesasignarLineaHandler(Permisos permisos, ILineaRepository lineas,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<DesasignarLineaCommand, DesasignacionConfirmada>(permisos, unidad, auditoria, reloj, "Lineas", "DesasignarLinea")
{
    protected override Task<DesasignacionConfirmada> Resultado(DesasignarLineaCommand m, RegistroCambio cambio, CancellationToken ct) =>
        Task.FromResult(new DesasignacionConfirmada(m.Id, cambio.OperacionId, cambio.Linea!.Numero, m.Datos.AsignacionId, Instante(m.Datos.FechaEfectiva),
            m.Datos.Uso?.DispositivoId, m.Datos.Uso?.LineaNuevaId));

    protected override async Task Aplicar(DesasignarLineaCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        var linea = await lineas.BuscarAsync(m.Id, ct) ?? throw Falta("la línea");
        ExigirCorporativa(linea);
        a.Linea = linea;
        var fecha = Instante(d.FechaEfectiva);
        a.Detallar("FechaEfectiva", null, fecha);
        var titular = Titular(linea, d.AsignacionId, fecha);
        var uso = ParaRetirar(linea, d.Uso, fecha);
        if (d.Uso?.LineaNuevaId is long id)
        {
            var nueva = await lineas.BuscarAsync(id, ct) ?? throw Falta("la línea de reemplazo");
            ValidarReemplazo(nueva, titular.EmpleadoId, fecha);
            var equipo = uso!.DispositivoId!.Value;
            nueva.Usos.Add(new() { Desde = fecha, DispositivoId = equipo });
            RegistrarReemplazo(a, nueva, equipo, fecha);
            a.Detallar("LineaNuevaId", null, id);
        }
        titular.Hasta = fecha;
        if (uso != null) uso.Hasta = fecha;
        a.Detallar("EmpleadoId", titular.EmpleadoId, null);
        a.Detallar("UsoId", uso?.Id, null);
    }
}
