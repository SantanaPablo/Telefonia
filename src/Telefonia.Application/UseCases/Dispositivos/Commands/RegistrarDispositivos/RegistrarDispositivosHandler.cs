namespace Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivos;

public sealed class RegistrarDispositivosHandler(
    Permisos permisos,
    Propietarios propietarios,
    IModeloRepository modelos,
    IDispositivoRepository equipos,
    IUnitOfWork tx,
    TimeProvider reloj,
    IAuditoriaRepository auditoria) : IHandler<RegistrarDispositivosCommand, ResultadoLote>
{
    public async Task<ResultadoLote> Handle(RegistrarDispositivosCommand m, CancellationToken ct)
    {
        Identificacion.ValidarFilas(m.Filas);
        if (m.Cantidad != m.Filas.Count)
            throw new Rechazo(Motivo.Invalido, "La cantidad confirmada difiere de las filas recibidas.");
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        // Conservar la huella de las altas E1 que serializaban el propietario como enum.
        var reintento = Reintento.Crear(m.ClaveReintento, "Alta", m.Filas.Select(f => new
        {
            f.ModeloId, f.ImeiPrincipal, Propietario = f.Propietario?.ToUpperInvariant() switch
            {
                "ARSA" => (object)1, "CLARO" => 2, _ => f.Propietario
            },
            f.CondicionStock, f.Evaluacion, f.UsoPermitido, f.ImeiSecundario, f.FechaClaro,
            f.CondicionFisica, f.Observaciones, f.Motivo
        }));
        if (reintento != null)
        {
            var previos = await equipos.ReintentoAsync(actor.Id, reintento.Clave, ct);
            if (previos.Count > 0)
            {
                reintento.Comprobar(previos[0]);
                return new(previos[0].OperacionId, previos.Select(x => Operaciones.Resultado(x, actor)).ToList());
            }
        }

        var catalogo = new Dictionary<long, Modelo>();
        foreach (var id in m.Filas.Select(f => f.ModeloId).Distinct())
            if (await modelos.BuscarAsync(id, ct) is { } modelo) catalogo.Add(id, modelo);
        var ocupados = await equipos.OcupadosAsync(Identificacion.Numeros(m.Filas), ct);
        var revision = Identificacion.Revisar(m.Filas, catalogo.Keys, ocupados, propietarios.Nombres);
        if (!revision.Valido) throw new RevisionRechazada(revision, ocupados.Count > 0);

        var operacion = Guid.NewGuid();
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var movimientos = new List<Movimiento>();
        foreach (var fila in m.Filas)
        {
            var estado = fila.Evaluacion == Evaluacion.Apto ? EstadoEquipo.Disponible : EstadoEquipo.EnRevision;
            var equipo = new Dispositivo
            {
                Modelo = catalogo[fila.ModeloId], ImeiPrincipal = fila.ImeiPrincipal,
                ImeiSecundario = fila.ImeiSecundario, Propietario = propietarios.Nombres.First(x => x.Equals(fila.Propietario, StringComparison.OrdinalIgnoreCase)),
                CondicionStock = (byte)fila.CondicionStock, CondicionFisica = fila.CondicionFisica,
                FechaClaro = fila.FechaClaro, UsoPermitido = (byte?)fila.UsoPermitido,
                Observaciones = fila.Observaciones, EstadoOperativo = (byte)estado, Version = 1
            };
            var movimiento = Operaciones.Movimiento(equipo, actor.Id, ahora, operacion,
                movimientos.Count + 1, "Alta", fila.Motivo, null, reintento);
            equipo.Movimientos.Add(movimiento);
            movimientos.Add(movimiento);
            equipos.Agregar(equipo);
            var cambio = Bitacora.Cambio(actor.Id, ahora, "RegistrarDispositivo", operacion,
                ("ModeloId", null, fila.ModeloId.ToString()), ("ImeiPrincipal", null, fila.ImeiPrincipal),
                ("ImeiSecundario", null, fila.ImeiSecundario), ("Propietario", null, fila.Propietario.ToString()),
                ("FechaClaro", null, fila.FechaClaro?.ToString("yyyy-MM-dd")), ("CondicionStock", null, fila.CondicionStock.ToString()),
                ("CondicionFisica", null, fila.CondicionFisica), ("UsoPermitido", null, fila.UsoPermitido?.ToString()),
                ("EstadoOperativo", null, estado.ToString()), ("Observaciones", null, fila.Observaciones),
                ("Motivo", null, fila.Motivo));
            cambio.Dispositivo = equipo;
            auditoria.Agregar(cambio);
        }
        await tx.ConfirmarAsync(ct);
        return new(operacion, movimientos.Select(x => Operaciones.Resultado(x, actor)).ToList());
    }
}
