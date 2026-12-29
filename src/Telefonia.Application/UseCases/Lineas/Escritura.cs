using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Lineas;

public record Confirmacion(long Id, Guid OperacionId);
public interface IEscritura { string? Clave { get; } }

public abstract class Escritura<T>(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, string modulo, string accion)
    : Escritura<T, Confirmacion>(permisos, unidad, auditoria, reloj, modulo, accion) where T : IEscritura
{
    protected override Task<Confirmacion> Resultado(T mensaje, RegistroCambio a, CancellationToken ct) =>
        Task.FromResult(new Confirmacion((a.EmpleadoId ?? a.PrestadorId ?? a.PlanId ?? a.LineaId ?? a.MotivoDevolucionId ?? a.DispositivoId)!.Value, a.OperacionId));
}

public abstract class Escritura<T, R>(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, string modulo, string accion) : IHandler<T, R> where T : IEscritura
{
    public async Task<R> Handle(T mensaje, CancellationToken ct)
    {
        await unidad.IniciarAsync(ct);
        var actor = await permisos.OperativoAsync(true, ct);
        var intento = Reintento.Crear(mensaje.Clave, accion, mensaje);
        if (intento != null && await auditoria.ReintentoAsync(actor.Id, intento.Clave, ct) is { } previo)
        {
            if (previo.Huella != intento.Huella)
                throw new Rechazo(Motivo.Conflicto, "La clave ya corresponde a otra solicitud.");
            return await Resultado(mensaje, previo, ct);
        }

        var cambio = new RegistroCambio
        {
            UsuarioId = actor.Id, OperacionId = Guid.NewGuid(), RegistradoUtc = reloj.GetUtcNow().UtcDateTime,
            Modulo = modulo, Accion = accion, ClaveReintento = intento?.Clave, Huella = intento?.Huella
        };
        await Aplicar(mensaje, cambio, ct);
        auditoria.Agregar(cambio);
        await unidad.ConfirmarAsync(ct);
        return await Resultado(mensaje, cambio, ct);
    }

    protected void Auditar(RegistroCambio cambio) => auditoria.Agregar(cambio);

    protected abstract Task<R> Resultado(T mensaje, RegistroCambio cambio, CancellationToken ct);

    protected abstract Task Aplicar(T mensaje, RegistroCambio cambio, CancellationToken ct);

    protected void RegistrarReemplazo(RegistroCambio origen, Linea destino, long dispositivoId, DateTime fecha)
    {
        var cambio = new RegistroCambio
        {
            UsuarioId = origen.UsuarioId, OperacionId = origen.OperacionId, RegistradoUtc = origen.RegistradoUtc,
            Modulo = origen.Modulo, Accion = "InstalarReemplazo", Linea = destino
        };
        cambio.Detallar("DispositivoId", null, dispositivoId);
        cambio.Detallar("FechaEfectiva", null, fecha);
        auditoria.Agregar(cambio);
    }
}

public static class DetalleOperacion
{
    public static void Detallar(this RegistroCambio a, string campo, object? antes, object? despues)
    {
        static string? Texto(object? dato) => dato is DateTime fecha ? fecha.ToString("O") : dato?.ToString();
        if (!Equals(antes, despues))
            a.Detalles.Add(new() { Campo = campo, Antes = Texto(antes), Despues = Texto(despues) });
    }
}
