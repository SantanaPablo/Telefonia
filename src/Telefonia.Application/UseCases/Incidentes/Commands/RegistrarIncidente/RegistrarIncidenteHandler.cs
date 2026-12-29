using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Incidentes.Commands.RegistrarIncidente;

public record RegistrarIncidenteCommand(ReporteIncidente Datos, string? Clave) : IEscritura;

public sealed class RegistrarIncidenteHandler(Permisos permisos, IEntregaRepository entregas, IIncidenteRepository incidentes,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarIncidenteCommand, ResultadoCierre>(permisos, unidad, auditoria, reloj, "Incidentes", "RegistrarIncidente")
{
    protected override async Task<ResultadoCierre> Resultado(RegistrarIncidenteCommand m, RegistroCambio a, CancellationToken ct)
    {
        var fila = (await incidentes.ConsultarAsync(a.OperacionId, null, null, ct)).Single();
        return new(a.OperacionId, [new(fila.Id, fila.DispositivoId, null, fila.AsignacionId)]);
    }

    protected override async Task Aplicar(RegistrarIncidenteCommand m, RegistroCambio a, CancellationToken ct)
    {
        var f = m.Datos;
        if (!Enum.IsDefined(f.Tipo)) throw Cierres.Invalido("Indicá robo o extravío.");
        var equipo = await entregas.EquipoAsync(f.DispositivoId, null, ct) ?? throw Falta("el dispositivo");
        var fecha = Instante(a.RegistradoUtc);
        var asignacion = Cierres.Validar(equipo, f.AsignacionId, fecha);
        DateTime? hecho = f.FechaIncidente.HasValue ? Instante(f.FechaIncidente.Value) : null;
        if (hecho > fecha || hecho < asignacion.Desde) throw Cierres.Invalido("La fecha debe corresponder a la asignación.");
        Cierres.Cerrar(equipo, asignacion, fecha, a);
        var estado = f.Tipo == TipoIncidente.Robo ? EstadoEquipo.Robado : EstadoEquipo.Extraviado;
        Cierres.RegistrarMovimiento(equipo, estado, fecha, f.Tipo.ToString(), null, f.Sd, a);
        incidentes.Agregar(new IncidenteDispositivo
        {
            OperacionId = a.OperacionId, UsuarioId = a.UsuarioId!.Value, Fecha = fecha, FechaIncidente = hecho,
            Sd = f.Sd?.Trim(), Observaciones = f.Observaciones, DispositivoId = equipo.Id, AsignacionId = asignacion.Id,
            Tipo = (byte)f.Tipo
        });
    }
}
