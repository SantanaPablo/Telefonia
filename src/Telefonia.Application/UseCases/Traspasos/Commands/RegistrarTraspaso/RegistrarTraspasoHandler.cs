using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Traspasos.Commands.RegistrarTraspaso;

public record RegistrarTraspasoCommand(SolicitudTraspaso Datos, string? Clave) : IEscritura;

public sealed class RegistrarTraspasoHandler(Permisos permisos, IEntregaRepository entregas, ILineaRepository lineas, IEmpleadoRepository empleados, ITraspasoRepository traspasos,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarTraspasoCommand, ResultadoCierre>(permisos, unidad, auditoria, reloj, "Traspasos", "RegistrarTraspaso")
{
    protected override async Task<ResultadoCierre> Resultado(RegistrarTraspasoCommand m, RegistroCambio a, CancellationToken ct)
    {
        var filas = new List<ReferenciaCierre>();
        foreach (var x in await traspasos.DispositivosAsync(a.OperacionId, null, null, ct))
            filas.Add(new(x.Id, x.DispositivoId, null, x.AsignacionId));
        foreach (var x in await traspasos.LineasAsync(a.OperacionId, null, null, ct))
            filas.Add(new(x.Id, null, x.LineaId, x.AsignacionId));
        return new(a.OperacionId, filas);
    }

    protected override async Task Aplicar(RegistrarTraspasoCommand m, RegistroCambio a, CancellationToken ct)
    {
        var f = m.Datos;
        var fecha = Instante(f.Fecha);
        if (f.Equipo == null && f.Linea == null) throw Cierres.Invalido("Indicá una línea, un equipo o ambos.");
        var externo = string.IsNullOrWhiteSpace(f.DestinatarioExterno) ? null : f.DestinatarioExterno.Trim();
        if (f.DestinatarioId.HasValue == (externo != null)) throw Cierres.Invalido("Indicá un empleado u otro destinatario.");
        if (f.DestinatarioId is long id && await empleados.BuscarAsync(id, ct) == null) throw Falta("el destinatario");

        if (f.Equipo is { } solicitud)
        {
            var equipo = await entregas.EquipoAsync(solicitud.DispositivoId, null, ct) ?? throw Falta("el equipo");
            var asignacion = Cierres.Validar(equipo, solicitud.AsignacionId, fecha);
            var conservar = (solicitud.LineasEnEquipoPropio ?? []).ToHashSet();
            var usos = equipo.Usos.Where(x => x.Hasta == null && conservar.Contains(x.LineaId)).ToList();
            if (conservar.Count != usos.Count || usos.Any(x => x.LineaId == f.Linea?.LineaId ||
                !x.Linea.Asignaciones.Any(y => y.EmpleadoId == f.DestinatarioId && y.Desde <= fecha && y.Hasta == null)))
                throw Conflicto("Revisá las líneas del destinatario que seguirán en el equipo propio.");
            Cierres.Cerrar(equipo, asignacion, fecha, a);
            foreach (var uso in usos)
            {
                uso.Linea.Usos.Add(new() { Desde = fecha, EsEquipoPropio = true });
                var registro = Cierres.Adicional(a, "CambiarUsoLinea", "Lineas");
                registro.Linea = uso.Linea;
                registro.Detallar("UsoAnteriorId", uso.Id, null);
                registro.Detallar("EsEquipoPropio", null, true);
                Auditar(registro);
            }
            equipo.TitularParticularId = f.DestinatarioId;
            equipo.TitularExterno = externo;
            Cierres.RegistrarMovimiento(equipo, EstadoEquipo.Transferido, fecha, "TraspasoDispositivo", null, f.Sd, a);
            a.Detallar("Propietario", equipo.Propietario, "Particular");
            a.Detallar("DestinatarioId", null, f.DestinatarioId);
            traspasos.Agregar(new TraspasoDispositivo
            {
                DispositivoId = equipo.Id, AsignacionId = asignacion.Id, PropietarioAnterior = equipo.Propietario,
                Fecha = fecha, Sd = f.Sd?.Trim(), Observaciones = f.Observaciones, UsuarioId = a.UsuarioId!.Value,
                OperacionId = a.OperacionId, DestinatarioId = f.DestinatarioId, DestinatarioExterno = externo
            });
        }
        if (f.Linea is { } numero)
        {
            var linea = await lineas.BuscarAsync(numero.LineaId, ct) ?? throw Falta("la línea");
            ExigirCorporativa(linea);
            var titular = Titular(linea, numero.AsignacionId, fecha);
            var cambio = f.Equipo == null ? a : Cierres.Adicional(a, a.Accion, a.Modulo);
            cambio.Linea = linea;
            cambio.Detallar("AsignacionId", titular.Id, null);
            cambio.Detallar("DestinatarioId", null, f.DestinatarioId);
            cambio.Detallar("SD", null, f.Sd);
            cambio.Detallar("FechaEfectiva", null, fecha);
            if (linea.Planes.Any(x => x.Hasta > fecha) || linea.Usos.Any(x => x.Hasta > fecha))
                throw Conflicto("Hay períodos posteriores al traspaso.");
            foreach (var plan in linea.Planes.Where(x => x.Hasta == null))
            {
                ValidarCierre(plan.Desde, fecha);
                plan.Hasta = fecha;
                cambio.Detallar("PlanId", plan.PlanId, null);
            }
            foreach (var uso in linea.Usos.Where(x => x.Hasta == null))
            {
                ValidarCierre(uso.Desde, fecha);
                uso.Hasta = fecha;
                cambio.Detallar("UsoId", uso.Id, null);
            }
            titular.Hasta = fecha;
            linea.TransferidaUtc = fecha;
            traspasos.Agregar(new TraspasoLinea
            {
                LineaId = linea.Id, AsignacionId = titular.Id, Fecha = fecha, Sd = f.Sd?.Trim(),
                Observaciones = f.Observaciones, UsuarioId = a.UsuarioId!.Value, OperacionId = a.OperacionId,
                DestinatarioId = f.DestinatarioId, DestinatarioExterno = externo
            });
            if (f.Equipo != null) Auditar(cambio);
        }
    }
}
