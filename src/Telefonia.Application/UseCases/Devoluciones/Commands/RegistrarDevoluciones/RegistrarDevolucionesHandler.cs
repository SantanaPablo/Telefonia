using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Devoluciones.Commands.RegistrarDevoluciones;

public record RegistrarDevolucionesCommand(LoteDevoluciones Datos, string? Clave) : IEscritura;

public sealed class RegistrarDevolucionesHandler(Permisos permisos, RecepcionEquipo recepcion,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarDevolucionesCommand, ResultadoCierre>(permisos, unidad, auditoria, reloj, "Devoluciones", "RegistrarDevoluciones")
{
    protected override async Task<ResultadoCierre> Resultado(RegistrarDevolucionesCommand m, RegistroCambio a, CancellationToken ct)
    {
        return await recepcion.ResultadoAsync(a.OperacionId, ct);
    }

    protected override async Task Aplicar(RegistrarDevolucionesCommand m, RegistroCambio a, CancellationToken ct)
    {
        if (m.Datos.Cantidad < 1 || m.Datos.Filas?.Count != m.Datos.Cantidad)
            throw Cierres.Invalido("Confirmá la cantidad exacta de filas.");
        var revisadas = new List<RecepcionValidada>();
        var ids = new HashSet<long>();
        foreach (var f in m.Datos.Filas)
        {
            try
            {
                var fila = await recepcion.RevisarAsync(f, ct);
                if (!ids.Add(fila.Equipo.Id)) throw Conflicto("Equipo repetido en el lote.");
                revisadas.Add(fila);
            }
            catch (Rechazo e) { throw new Rechazo(e.Motivo, $"Fila {revisadas.Count + 1}: {e.Message}"); }
        }
        for (var i = 0; i < revisadas.Count; i++)
        {
            var cambio = i == 0 ? a : Cierres.Adicional(a, a.Accion, a.Modulo);
            recepcion.Aplicar(revisadas[i], cambio, i + 1);
            if (i != 0) Auditar(cambio);
        }
    }
}
