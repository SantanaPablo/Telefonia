using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using static Telefonia.Application.Rules.Entregas.ReglasEntrega;

namespace Telefonia.Application.UseCases.Entregas;

public abstract class ConfirmarEntregas<T>(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, IEntregaRepository entregas, PreparacionEntrega preparacion, string accion)
    : IHandler<T, ResultadoEntregas> where T : IEscritura
{
    protected abstract LoteEntregas Solicitud(T mensaje, Entrega? despacho);
    protected virtual long? EntregaParaRecibir(T mensaje) => null;

    public async Task<ResultadoEntregas> Handle(T m, CancellationToken ct)
    {
        await unidad.IniciarAsync(ct);
        var actor = await permisos.OperativoAsync(true, ct);
        var intento = Reintento.Crear(m.Clave, accion, m);
        var recibir = EntregaParaRecibir(m);
        if (intento != null && await auditoria.ReintentoAsync(actor.Id, intento.Clave, ct) is { } previo)
        {
            if (previo.Huella != intento.Huella) throw Conflicto("Clave utilizada para otra solicitud.");
            var anteriores = recibir.HasValue
                ? new List<Entrega> { (await entregas.ParaRecibirAsync(recibir.Value, ct))! }
                : await entregas.OperacionAsync(previo.OperacionId, ct);
            return Resultado(previo.OperacionId, anteriores, recibir.HasValue,
                recibir.HasValue ? null : Solicitud(m, null),
                previo.Detalles.Any(x => x.Campo == "AnteriorResuelto"));
        }

        Entrega? envio = null;
        if (recibir.HasValue)
        {
            envio = await entregas.ParaRecibirAsync(recibir.Value, ct) ?? throw Falta("el despacho");
            if (envio.FechaRecepcion != null) throw Conflicto("Ya se recibió esta entrega.");
        }
        var lote = Solicitud(m, envio);
        if (lote.Filas == null || lote.Cantidad < 1 || lote.Filas.Count != lote.Cantidad)
            throw Invalido("Confirmá la cantidad exacta de filas.");
        var filas = new List<FilaPreparada>();
        foreach (var s in lote.Filas)
        {
            if (s == null) throw Invalido("Fila vacía.");
            try
            {
                var equipo = await preparacion.IdentificarAsync(s, ct);
                filas.Add(await preparacion.PrepararAsync(s, equipo, recibir.HasValue, ct, envio?.AsignacionAnteriorId));
            }
            catch (Rechazo e) { throw new Rechazo(e.Motivo, $"Fila {filas.Count + 1}: {e.Message}"); }
        }
        var conflictos = PreparacionEntrega.Conflictos(filas.Select((x, i) => (i + 1, x)));
        if (conflictos.Count != 0)
            throw Conflicto(string.Join(" ", conflictos.Select(x => $"Fila {x.Key}: {string.Join(" ", x.Value)}")));
        var operacion = Guid.NewGuid();
        var resultado = new List<Entrega>();
        foreach (var fila in filas)
        {
            var orden = resultado.Count + 1;
            var s = fila.Datos;
            var equipo = fila.Equipo;
            var e = envio ?? new Entrega
            {
                OperacionId = operacion, Fila = orden, EmpleadoId = s.EmpleadoId, Dispositivo = equipo,
                AsignacionAnteriorId = fila.AsignacionAnteriorId, AnteriorId = s.AnteriorId, LineaId = s.LineaId, UsoAnteriorId = s.UsoAnteriorId, UsuarioId = actor.Id,
                Sd = string.IsNullOrWhiteSpace(s.Sd) ? null : s.Sd.Trim(), FechaSalida = fila.Fecha,
                Medio = (byte)s.Medio, Modalidad = (byte)s.Modalidad, CondicionStock = equipo.CondicionStock,
                CondicionFisica = equipo.CondicionFisica, Guia = s.Guia, Notas = s.Notas
            };
            if (envio == null) entregas.Agregar(e);
            var estado = (EstadoEquipo)equipo.EstadoOperativo;
            var recibido = s.Medio == MedioEntrega.EnMano;
            if (recibido)
            {
                e.FechaRecepcion = fila.Fecha;
                e.RecibidoPorId = actor.Id;
                e.ReceptorId = s.ReceptorId;
                e.ReceptorExterno = s.ReceptorExterno?.Trim();
                e.Asignacion = new() { Dispositivo = equipo, EmpleadoId = s.EmpleadoId, Desde = fila.Fecha, Modalidad = e.Modalidad };
                if (fila.Linea != null && fila.Uso?.DispositivoId != equipo.Id)
                {
                    if (fila.Uso != null) fila.Uso.Hasta = fila.Fecha;
                    fila.Linea.Usos.Add(new() { Dispositivo = equipo, Desde = fila.Fecha });
                }
                if (fila.Devolucion is { } devolucion)
                {
                    var cierre = Rules.Devoluciones.Cierres.Adicional(new RegistroCambio
                    {
                        UsuarioId = actor.Id, OperacionId = operacion, RegistradoUtc = reloj.GetUtcNow().UtcDateTime
                    }, "RegistrarDevolucion", "Devoluciones");
                    preparacion.Devolver(devolucion, cierre, -orden);
                    auditoria.Agregar(cierre);
                }
                else if (fila.Anterior != null)
                    Mover(fila.Anterior, "RecambioPendiente", -orden, (EstadoEquipo)fila.Anterior.EstadoOperativo);
            }
            equipo.EstadoOperativo = (byte)(recibido ? EstadoEquipo.Asignado : EstadoEquipo.EnTransito);
            Mover(equipo, envio != null ? "Recepcion" : recibido ? "Entrega" : "Despacho", orden, estado);

            void Mover(Dispositivo d, string tipo, int numero, EstadoEquipo previo)
            {
                d.Version++;
                var mov = Operaciones.Movimiento(d, actor.Id, fila.Fecha, operacion, numero, tipo, null, previo, null);
                mov.Entrega = e;
                d.Movimientos.Add(mov);
            }

            var cambio = new RegistroCambio { Entrega = e, UsuarioId = actor.Id, OperacionId = operacion,
                Modulo = "Entregas", Accion = accion, RegistradoUtc = reloj.GetUtcNow().UtcDateTime,
                ClaveReintento = orden == 1 ? intento?.Clave : null, Huella = orden == 1 ? intento?.Huella : null };
            cambio.Detallar("Estado", estado, (EstadoEquipo)equipo.EstadoOperativo);
            cambio.Detallar("DispositivoId", null, equipo.Id);
            cambio.Detallar("EmpleadoId", null, e.EmpleadoId);
            cambio.Detallar("FechaEfectiva", null, fila.Fecha);
            cambio.Detallar("SD", null, e.Sd);
            cambio.Detallar("AnteriorId", null, e.AnteriorId);
            if (recibir.HasValue && e.AnteriorId.HasValue && fila.Anterior == null)
                cambio.Detallar("AnteriorResuelto", null, true);
            cambio.Detallar("LineaId", null, e.LineaId);
            cambio.Detallar("UsoAnteriorId", null, e.UsoAnteriorId);
            cambio.Detallar("Modalidad", null, s.Modalidad);
            auditoria.Agregar(cambio);
            resultado.Add(e);
        }
        await unidad.ConfirmarAsync(ct);
        return Resultado(operacion, resultado, recibir.HasValue, lote, recibir.HasValue && filas[0].Anterior == null);
    }

    private static ResultadoEntregas Resultado(Guid operacion, List<Entrega> entregas, bool recepcion, LoteEntregas? lote, bool anteriorResuelto) =>
        new(operacion, entregas.Select(e =>
        {
            var asignado = recepcion || e.Medio == (byte)MedioEntrega.EnMano;
            return new ReferenciaEntrega(e.Fila, e.Id, e.DispositivoId, e.AnteriorId,
                asignado ? EstadoEquipo.Asignado : EstadoEquipo.EnTransito, asignado && e.AnteriorId.HasValue && !anteriorResuelto &&
                (recepcion || lote!.Filas[e.Fila - 1].DevolucionAnterior == null));
        }).ToList());
}
