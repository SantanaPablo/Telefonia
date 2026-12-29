using Telefonia.Application.Rules.Entregas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Entregas.ReglasEntrega;

namespace Telefonia.Application.UseCases.Entregas;

public record FilaPreparada(Salida Datos, DateTime Fecha, Dispositivo Equipo, Dispositivo? Anterior,
    Linea? Linea, UsoLineaEquipo? Uso);

public sealed class PreparacionEntrega(IEntregaRepository entregas, IEmpleadoRepository empleados, ILineaRepository lineas)
{
    public async Task<Dispositivo> IdentificarAsync(Salida s, CancellationToken ct)
    {
        ValidarFila(s);
        return await entregas.EquipoAsync(s.DispositivoId, s.Imei, ct) ?? throw Falta("el dispositivo");
    }

    public async Task<FilaPreparada> PrepararAsync(Salida s, Dispositivo equipo, bool recepcion, CancellationToken ct)
    {
        var fecha = Instante(s.FechaSalida);
        Equipo(equipo, s, fecha, recepcion);
        ValidarTitular(await empleados.BuscarAsync(s.EmpleadoId, ct));
        if (s.ReceptorId is long receptor && await empleados.BuscarAsync(receptor, ct) == null)
            throw Falta("el receptor");
        Dispositivo? anterior = null;
        if (s.AnteriorId is long id)
        {
            if (id == equipo.Id) throw Invalido("El anterior y el nuevo deben ser distintos.");
            anterior = await entregas.EquipoAsync(id, null, ct) ?? throw Falta("el equipo anterior");
            if (!anterior.Asignaciones.Any(x => x.EmpleadoId == s.EmpleadoId && x.Desde <= fecha && x.Hasta == null))
                throw Conflicto("El equipo anterior no está a cargo del destinatario.");
            if (!recepcion && await entregas.TieneRecambioAsync(id, ct))
                throw Conflicto("El anterior ya está relacionado con otro recambio.");
        }

        Linea? linea = null;
        UsoLineaEquipo? uso = null;
        if (s.LineaId is long lineaId)
        {
            linea = await lineas.BuscarAsync(lineaId, ct) ?? throw Falta("la línea");
            uso = ValidarLinea(linea, s, equipo.Id, fecha);
        }
        return new(s, fecha, equipo, anterior, linea, uso);
    }

    public static Dictionary<int, List<string>> Conflictos(IEnumerable<(int Fila, FilaPreparada Datos)> filas)
    {
        var errores = new Dictionary<int, List<string>>();
        var equipos = new Dictionary<long, int>();
        var lineas = new Dictionary<long, int>();
        foreach (var (fila, datos) in filas)
        {
            Comprobar(equipos, datos.Equipo.Id, fila, "Equipo");
            if (datos.Anterior != null) Comprobar(equipos, datos.Anterior.Id, fila, "Equipo");
            if (datos.Linea != null) Comprobar(lineas, datos.Linea.Id, fila, "Línea");
        }
        return errores;

        void Comprobar(Dictionary<long, int> encontrados, long id, int fila, string nombre)
        {
            if (encontrados.TryAdd(id, fila)) return;
            var primera = encontrados[id];
            errores.TryAdd(primera, []);
            errores.TryAdd(fila, []);
            errores[primera].Add($"{nombre} en común con fila {fila}.");
            errores[fila].Add($"{nombre} en común con fila {primera}.");
        }
    }
}
