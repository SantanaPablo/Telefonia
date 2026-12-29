using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Devoluciones;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Entregas.ReglasEntrega;

namespace Telefonia.Application.UseCases.Entregas;

public record FilaPreparada(Salida Datos, DateTime Fecha, Dispositivo Equipo, Dispositivo? Anterior,
    Linea? Linea, UsoLineaEquipo? Uso, long? AsignacionAnteriorId, RecepcionValidada? Devolucion);

public sealed class PreparacionEntrega(IEntregaRepository entregas, IEmpleadoRepository empleados, ILineaRepository lineas,
    RecepcionEquipo recepciones)
{
    public async Task<Dispositivo> IdentificarAsync(Salida s, CancellationToken ct)
    {
        ValidarFila(s);
        return await entregas.EquipoAsync(s.DispositivoId, s.Imei, ct) ?? throw Falta("el dispositivo");
    }

    public async Task<FilaPreparada> PrepararAsync(Salida s, Dispositivo equipo, bool recepcion, CancellationToken ct, long? anteriorEsperada = null)
    {
        var fecha = Instante(s.FechaSalida);
        Equipo(equipo, s, fecha, recepcion);
        ValidarTitular(await empleados.BuscarAsync(s.EmpleadoId, ct));
        if (s.ReceptorId is long receptor && await empleados.BuscarAsync(receptor, ct) == null)
            throw Falta("el receptor");
        Dispositivo? anterior = null;
        RecepcionValidada? devolucion = null;
        long? asignacionAnterior = null;
        if (s.DevolucionAnterior != null && (s.AnteriorId == null || s.Medio != MedioEntrega.EnMano))
            throw Invalido("La devolución simultánea requiere un recambio en mano.");
        if (s.AnteriorId is long id)
        {
            if (id == equipo.Id) throw Invalido("El anterior y el nuevo deben ser distintos.");
            anterior = await entregas.EquipoAsync(id, null, ct) ?? throw Falta("el equipo anterior");
            var vinculo = anterior.Asignaciones.SingleOrDefault(x => x.EmpleadoId == s.EmpleadoId &&
                (anteriorEsperada != null ? x.Id == anteriorEsperada : x.Hasta == null));
            if (vinculo == null || vinculo.Desde > fecha)
                throw Conflicto("El equipo anterior no está a cargo del destinatario.");
            asignacionAnterior = vinculo.Id;
            if (s.DevolucionAnterior != null)
                devolucion = await recepciones.ValidarAsync(anterior, vinculo.Id, fecha, s.DevolucionAnterior, ct);
            if (vinculo.Hasta != null) anterior = null;
            if (!recepcion && await entregas.TieneRecambioAsync(vinculo.Id, ct))
                throw Conflicto("El anterior ya está relacionado con otro recambio.");
        }

        Linea? linea = null;
        UsoLineaEquipo? uso = null;
        if (s.LineaId is long lineaId)
        {
            linea = await lineas.BuscarAsync(lineaId, ct) ?? throw Falta("la línea");
            uso = ValidarLinea(linea, s, equipo.Id, fecha);
        }
        return new(s, fecha, equipo, anterior, linea, uso, asignacionAnterior, devolucion);
    }

    public void Devolver(RecepcionValidada fila, Domain.Entidades.Auditoria cambio, int orden) =>
        recepciones.Aplicar(fila, cambio, orden);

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
