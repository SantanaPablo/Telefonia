namespace Telefonia.Application.Rules.Acceso;

public static class Claves
{
    public static void Establecer(Usuario cuenta, string clave, Politica politica, IIdentidad identidad)
    {
        if (string.IsNullOrWhiteSpace(clave) || clave.Length < politica.MinimoClave)
            throw new Rechazo(Motivo.Invalido, $"La clave requiere al menos {politica.MinimoClave} caracteres.");
        cuenta.PasswordHash = identidad.CrearHash(cuenta, clave);
        cuenta.Fallos = 0;
        cuenta.BloqueoHasta = null;
    }
}
