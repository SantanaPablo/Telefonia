namespace Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivo;

public sealed record RegistrarDispositivoCommand(AltaEquipo Equipo, string? ClaveReintento);
