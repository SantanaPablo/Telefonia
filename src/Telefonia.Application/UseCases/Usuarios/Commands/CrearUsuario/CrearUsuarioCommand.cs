namespace Telefonia.Application.UseCases.Usuarios.Commands.CrearUsuario;

public sealed record CrearUsuarioCommand(string Legajo, string Nombre, string Correo, string Rol, string Clave);
