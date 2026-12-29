using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Devoluciones.Lectura;

namespace Telefonia.Application.UseCases.Devoluciones.Queries.RevisarDevoluciones;

public record RevisarDevolucionesQuery(List<FilaDevolucion> Datos);

public sealed class RevisarDevolucionesHandler(Permisos permisos, RecepcionEquipo recepcion)
    : IHandler<RevisarDevolucionesQuery, RevisionDevoluciones>
{
    public async Task<RevisionDevoluciones> Handle(RevisarDevolucionesQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(true, ct);
        if (m.Datos.Count == 0) throw Cierres.Invalido("Seleccioná las filas.");
        var filas = new List<RevisionDevolucion>();
        foreach (var datos in m.Datos)
        {
            try
            {
                var fila = await recepcion.RevisarAsync(datos, ct);
                filas.Add(new(filas.Count + 1, fila.Equipo.Id, fila.Asignacion.EmpleadoId, []));
            }
            catch (Rechazo e) { filas.Add(new(filas.Count + 1, datos?.DispositivoId, null, [e.Message])); }
        }
        foreach (var grupo in filas.Where(x => x.DispositivoId != null).GroupBy(x => x.DispositivoId).Where(x => x.Count() > 1))
            foreach (var fila in grupo) fila.Errores.Add("Equipo repetido en el lote.");
        return new(filas.All(x => x.Errores.Count == 0), filas);
    }
}
