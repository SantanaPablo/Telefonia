namespace Telefonia.Application.UseCases.Dispositivos.Commands.RegistrarDispositivos;

public sealed record RegistrarDispositivosCommand(List<AltaEquipo> Filas, int Cantidad, string? ClaveReintento);
