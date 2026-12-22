namespace Telefonia.Application.UseCases.Acceso.Commands.RegistrarDenegacion;

public sealed record RegistrarDenegacionCommand(long? UsuarioId, string Accion);
