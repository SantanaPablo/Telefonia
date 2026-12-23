namespace Telefonia.Application.UseCases.Dispositivos.Commands.HabilitarDispositivo;

public sealed record HabilitarDispositivoCommand(long Id, long Version, UsoEquipo UsoPermitido, string? Motivo, string? ClaveReintento);
