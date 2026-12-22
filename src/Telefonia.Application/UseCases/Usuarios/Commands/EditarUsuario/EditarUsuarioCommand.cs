namespace Telefonia.Application.UseCases.Usuarios.Commands.EditarUsuario;

public sealed record EditarUsuarioCommand(long Id, string Legajo, string Nombre, string Correo);
