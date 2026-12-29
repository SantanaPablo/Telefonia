using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.CambiarUsoLinea;

public record CambiarUsoLineaCommand(long Id, CambioUso Datos, string? Clave) : IEscritura;

public sealed class CambiarUsoLineaHandler(Permisos permisos, ILineaRepository lineas, IDispositivoRepository equipos,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<CambiarUsoLineaCommand>(permisos, unidad, auditoria, reloj, "Lineas", "CambiarUsoLinea")
{
    protected override async Task Aplicar(CambiarUsoLineaCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        var linea = await lineas.BuscarAsync(m.Id, ct) ?? throw Falta("la línea");
        ExigirCorporativa(linea);
        a.Linea = linea;
        var fecha = Instante(d.FechaEfectiva);
        a.Detallar("FechaEfectiva", null, fecha);
        if (!linea.Asignaciones.Any(x => x.Desde <= fecha && x.Hasta == null))
            throw Conflicto("Se requiere una titularidad vigente para informar el uso.");
        var anterior = linea.Usos.SingleOrDefault(x => x.Hasta == null);
        if (anterior?.Id != d.UsoId) throw Conflicto("El uso anterior no coincide.");
        if (anterior == null && d.Destino == null) throw new Rechazo(Motivo.Invalido, "Indicá el destino.");
        if (anterior != null)
        {
            ValidarCierre(anterior.Desde, fecha);
            anterior.Hasta = fecha;
            a.Detallar("UsoId", anterior.Id, null);
        }
        ValidarInicio(linea.Usos.Select(x => x.Hasta), fecha);
        if (d.Destino is { } destino)
        {
            ValidarDestino(destino);
            if (destino.DispositivoId is long id)
                ValidarEquipoReceptor(await equipos.ParaActualizarAsync(id, ct),
                    linea.Asignaciones.Single(x => x.Hasta == null).EmpleadoId);
            linea.Usos.Add(new() { Desde = fecha, DispositivoId = destino.DispositivoId,
                EsEquipoPropio = destino.EsEquipoPropio, DescripcionEquipoPropio = destino.DescripcionEquipoPropio });
            a.Detallar("UsoNuevo", null, destino.DispositivoId?.ToString() ?? "Propio");
            a.Detallar("DescripcionEquipoPropio", null, destino.DescripcionEquipoPropio);
        }
    }
}
