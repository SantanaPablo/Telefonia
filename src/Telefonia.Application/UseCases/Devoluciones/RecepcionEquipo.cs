using CambioAuditado = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Devoluciones;

public record RecepcionValidada(Dispositivo Equipo, AsignacionDispositivo Asignacion, DateTime Fecha,
    DatosDevolucion Datos, MotivoDevolucion Motivo, EstadoEquipo Estado);

public sealed class RecepcionEquipo(IEntregaRepository entregas, IMotivoDevolucionRepository motivos,
    IDevolucionRepository devoluciones)
{
    public async Task<ResultadoCierre> ResultadoAsync(Guid operacion, CancellationToken ct)
    {
        var filas = await devoluciones.ConsultarAsync(operacion, null, null, ct);
        return new(operacion, filas.Select(x => new ReferenciaCierre(x.Id, x.DispositivoId, null, x.AsignacionId)).ToList());
    }

    public async Task<RecepcionValidada> RevisarAsync(FilaDevolucion f, CancellationToken ct)
    {
        if (f == null || (f.DispositivoId == null) == (f.Imei == null))
            throw Cierres.Invalido("Indicá el ID o un IMEI.");
        if (f.Imei != null) Identificacion.Validar(f.Imei);
        var equipo = await entregas.EquipoAsync(f.DispositivoId, f.Imei, ct) ?? throw Falta("el dispositivo");
        return await ValidarAsync(equipo, f.AsignacionId, Instante(f.FechaDevolucion), f.Datos, ct);
    }

    public async Task<RecepcionValidada> ValidarAsync(Dispositivo equipo, long id, DateTime fecha,
        DatosDevolucion datos, CancellationToken ct)
    {
        if (datos == null) throw Cierres.Invalido("Completá los datos de devolución.");
        var asignacion = Cierres.Validar(equipo, id, fecha);
        var motivo = await motivos.BuscarAsync(datos.MotivoId, ct) ?? throw Falta("el motivo");
        return new(equipo, asignacion, fecha, datos, motivo, Cierres.Estado(datos, equipo.UsoPermitido));
    }

    public void Aplicar(RecepcionValidada r, CambioAuditado a, int fila)
    {
        var d = r.Equipo;
        var datos = r.Datos;
        Cierres.Cerrar(d, r.Asignacion, r.Fecha, a);
        a.Detallar("CondicionStock", (CondicionStock)d.CondicionStock, datos.CondicionStock);
        a.Detallar("CondicionFisica", d.CondicionFisica, datos.CondicionFisica ?? d.CondicionFisica);
        a.Detallar("Motivo", null, r.Motivo.Nombre);
        a.Detallar("UsoPermitido", (UsoEquipo?)d.UsoPermitido, datos.UsoPermitido ?? (UsoEquipo?)d.UsoPermitido);
        d.CondicionStock = (byte)datos.CondicionStock;
        d.CondicionFisica = datos.CondicionFisica ?? d.CondicionFisica;
        d.UsoPermitido = (byte?)datos.UsoPermitido ?? d.UsoPermitido;
        devoluciones.Agregar(new Devolucion
        {
            DispositivoId = d.Id, AsignacionId = r.Asignacion.Id, MotivoId = r.Motivo.Id, Motivo = r.Motivo.Nombre,
            Destino = (byte)datos.Destino, CondicionStock = d.CondicionStock, CondicionFisica = d.CondicionFisica,
            UsoPermitido = d.UsoPermitido, Fecha = r.Fecha, Sd = datos.Sd?.Trim(), Observaciones = datos.Observaciones,
            UsuarioId = a.UsuarioId!.Value, OperacionId = a.OperacionId
        });
        Cierres.RegistrarMovimiento(d, r.Estado, r.Fecha, "Devolucion", r.Motivo.Nombre, datos.Sd, a, fila);
    }
}
