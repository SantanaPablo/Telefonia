using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.Rules.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Queries.RevisarEntregas;

public record RevisarEntregasQuery(List<Salida> Datos);

public sealed class RevisarEntregasHandler(Permisos permisos, PreparacionEntrega preparacion)
    : IHandler<RevisarEntregasQuery, RevisionEntregas>
{
    public async Task<RevisionEntregas> Handle(RevisarEntregasQuery m, CancellationToken ct)
    {
        var actor = await permisos.OperativoAsync(true, ct);
        if (m.Datos.Count == 0) throw ReglasEntrega.Invalido("Seleccioná equipos.");
        var filas = new List<RevisionEntrega>();
        var preparadas = new List<(int, FilaPreparada)>();
        foreach (var s in m.Datos)
        {
            var revision = new RevisionEntrega(filas.Count + 1, null, []);
            try
            {
                if (s == null) throw ReglasEntrega.Invalido("Fila vacía.");
                var equipo = await preparacion.IdentificarAsync(s, ct);
                revision = revision with { Equipo = Disponibilidad.Ficha(equipo, actor) };
                preparadas.Add((revision.Fila, await preparacion.PrepararAsync(s, equipo, false, ct)));
            }
            catch (Rechazo e) { revision.Errores.Add(e.Message); }
            filas.Add(revision);
        }
        foreach (var (fila, errores) in PreparacionEntrega.Conflictos(preparadas))
            filas[fila - 1].Errores.AddRange(errores);
        return new(filas.All(x => x.Errores.Count == 0), filas);
    }
}
