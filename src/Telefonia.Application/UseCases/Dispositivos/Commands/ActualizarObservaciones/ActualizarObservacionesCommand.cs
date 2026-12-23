namespace Telefonia.Application.UseCases.Dispositivos.Commands.ActualizarObservaciones;

public sealed record ActualizarObservacionesCommand(long Id, long Version, string? Observaciones, string Motivo);
