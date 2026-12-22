namespace Telefonia.Application.UseCases.Acceso.Commands.CerrarSesion;

public sealed class CerrarSesionHandler(
    IUnitOfWork tx,
    Permisos permisos,
    IEventoAccesoRepository eventos,
    TimeProvider reloj) : IHandler<CerrarSesionCommand, bool>
{
    public async Task<bool> Handle(CerrarSesionCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var sesion = await permisos.ExigirAsync(false, ct);
        sesion.Revocada = true;
        eventos.Agregar(Registro.Evento(sesion.UsuarioId, "Cierre", reloj.GetUtcNow().UtcDateTime));
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
