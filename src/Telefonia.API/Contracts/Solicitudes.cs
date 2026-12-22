namespace Telefonia.API.Contracts;

public sealed record IniciarSesionRequest(string Legajo, string Clave);
public sealed record CambiarClaveRequest(string ClaveActual, string ClaveNueva);
public sealed record CrearUsuarioRequest(string Legajo, string Nombre, string Correo, string Rol, string Clave);
public sealed record RestablecerClaveUsuarioRequest(string ClaveNueva);
public sealed record EditarUsuarioRequest(string Legajo, string Nombre, string Correo);
public sealed record CambiarRolRequest(string Rol);
