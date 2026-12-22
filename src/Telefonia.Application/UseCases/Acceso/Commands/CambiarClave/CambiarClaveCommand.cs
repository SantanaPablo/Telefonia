namespace Telefonia.Application.UseCases.Acceso.Commands.CambiarClave;

public sealed record CambiarClaveCommand(string ClaveActual, string ClaveNueva);
