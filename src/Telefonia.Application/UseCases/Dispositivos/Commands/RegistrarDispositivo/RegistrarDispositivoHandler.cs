using Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivos;

namespace Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivo;

public sealed class RegistrarDispositivoHandler(IHandler<RegistrarDispositivosCommand, ResultadoLote> altas)
    : IHandler<RegistrarDispositivoCommand, ResultadoEquipo>
{
    public async Task<ResultadoEquipo> Handle(RegistrarDispositivoCommand m, CancellationToken ct)
    {
        var resultado = await altas.Handle(new([m.Equipo], 1, m.ClaveReintento), ct);
        return resultado.Filas.Single();
    }
}
