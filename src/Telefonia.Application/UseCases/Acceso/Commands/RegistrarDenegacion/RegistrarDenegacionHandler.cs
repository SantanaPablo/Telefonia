namespace Telefonia.Application.UseCases.Acceso.Commands.RegistrarDenegacion;

public sealed class RegistrarDenegacionHandler(
    IUnitOfWork tx,
    IEventoAccesoRepository eventos,
    TimeProvider reloj) : IHandler<RegistrarDenegacionCommand, bool>
{
    public async Task<bool> Handle(RegistrarDenegacionCommand m, CancellationToken ct)
    {
        eventos.Agregar(Registro.Evento(m.UsuarioId, m.Accion, reloj.GetUtcNow().UtcDateTime, "Denegado"));
        await tx.ConfirmarAsync(ct);
        return true;
    }
}
