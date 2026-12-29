using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.RegistrarLinea;

public record RegistrarLineaCommand(AltaLinea Datos, string? Clave) : IEscritura;

public sealed class RegistrarLineaHandler(Permisos permisos, ILineaRepository lineas, IEmpleadoRepository empleados, IPlanServicioRepository planes, IDispositivoRepository equipos,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarLineaCommand>(permisos, unidad, auditoria, reloj, "Lineas", "RegistrarLinea")
{
    protected override async Task Aplicar(RegistrarLineaCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        ValidarNumero(d.Numero);
        ValidarEstado(d.EstadoServicio);
        if (await lineas.ExisteNumeroAsync(d.Numero, ct)) throw Conflicto("Número ya registrado.");
        var linea = new Linea { Numero = d.Numero, EstadoServicio = (byte)d.EstadoServicio };
        a.Linea = linea;
        a.Detallar("Numero", null, d.Numero);
        a.Detallar("EstadoServicio", null, d.EstadoServicio);
        var fecha = Instante(d.FechaEfectiva ?? a.RegistradoUtc);
        if (d.PlanId.HasValue || d.EmpleadoId.HasValue) a.Detallar("FechaEfectiva", null, fecha);
        if (d.PlanId is long plan)
        {
            if (await planes.BuscarAsync(plan, ct) == null) throw Falta("el plan");
            linea.Planes.Add(new() { PlanId = plan, Desde = fecha });
            a.Detallar("PlanId", null, plan);
        }
        if (d.EmpleadoId is long titular)
        {
            ValidarTitular(await empleados.BuscarAsync(titular, ct));
            linea.Asignaciones.Add(new() { EmpleadoId = titular, Desde = fecha });
            a.Detallar("EmpleadoId", null, titular);
        }
        if (d.Uso is { } destino)
        {
            if (!d.EmpleadoId.HasValue) throw Conflicto("El uso informado requiere titular en esta etapa.");
            ValidarDestino(destino);
            if (destino.DispositivoId is long id)
                ValidarEquipoReceptor(await equipos.ParaActualizarAsync(id, ct),
                    d.EmpleadoId.Value);
            linea.Usos.Add(new() { Desde = fecha, DispositivoId = destino.DispositivoId,
                EsEquipoPropio = destino.EsEquipoPropio, DescripcionEquipoPropio = destino.DescripcionEquipoPropio });
            a.Detallar("UsoNuevo", null, destino.DispositivoId?.ToString() ?? "Propio");
            a.Detallar("DescripcionEquipoPropio", null, destino.DescripcionEquipoPropio);
        }
        lineas.Agregar(linea);
    }
}
