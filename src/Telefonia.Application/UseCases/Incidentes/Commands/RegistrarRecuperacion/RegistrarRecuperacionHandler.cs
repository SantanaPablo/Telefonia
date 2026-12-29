using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Incidentes.Commands.RegistrarRecuperacion;

public record RegistrarRecuperacionCommand(long Id, Recuperacion Datos, string? Clave) : IEscritura;

public sealed class RegistrarRecuperacionHandler(Permisos permisos, IEntregaRepository entregas, IIncidenteRepository incidentes,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarRecuperacionCommand, ResultadoCierre>(permisos, unidad, auditoria, reloj, "Incidentes", "RegistrarRecuperacion")
{
    protected override async Task<ResultadoCierre> Resultado(RegistrarRecuperacionCommand m, RegistroCambio a, CancellationToken ct)
    {
        var fila = (await incidentes.ConsultarAsync(a.OperacionId, null, null, ct)).Single();
        return new(a.OperacionId, [new(fila.Id, fila.DispositivoId, null, fila.AsignacionId)]);
    }

    protected override async Task Aplicar(RegistrarRecuperacionCommand m, RegistroCambio a, CancellationToken ct)
    {
        var incidente = await incidentes.BuscarAsync(m.Id, ct) ?? throw Falta("el incidente");
        var equipo = await entregas.EquipoAsync(incidente.DispositivoId, null, ct) ?? throw Falta("el dispositivo");
        var fecha = Instante(m.Datos.Fecha);
        if (incidente.FechaRecuperacion != null || fecha < incidente.Fecha ||
            (EstadoEquipo)equipo.EstadoOperativo is not (EstadoEquipo.Robado or EstadoEquipo.Extraviado))
            throw Conflicto("Revisá la fecha y el estado del incidente.");
        incidente.OperacionRecuperacionId = a.OperacionId;
        incidente.FechaRecuperacion = fecha;
        incidente.RecuperadoPorId = a.UsuarioId;
        incidente.SdRecuperacion = m.Datos.Sd?.Trim();
        incidente.ObservacionesRecuperacion = m.Datos.Observaciones;
        a.Detallar("IncidenteId", null, incidente.Id);
        Cierres.RegistrarMovimiento(equipo, EstadoEquipo.EnRevision, fecha, "Recuperacion", null, m.Datos.Sd, a);
    }
}
