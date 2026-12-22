using System.Net.Mail;

namespace Telefonia.Application.Rules.Usuarios;

public static class Cuentas
{
    public static string Normalizar(string? valor) => valor?.Trim().ToUpperInvariant() ?? "";

    public static void Validar(string legajo, string nombre, string correo)
    {
        if (string.IsNullOrWhiteSpace(legajo) || string.IsNullOrWhiteSpace(nombre)
            || !MailAddress.TryCreate(correo?.Trim(), out var email) || email.Address != correo!.Trim())
            throw new Rechazo(Motivo.Invalido, "Revisá legajo, nombre y correo.");
    }

    public static void ProtegerUltimo(Usuario cuenta, int cantidad)
    {
        if (cuenta.Activo && cuenta.Rol.Nombre == Permisos.Admin && cantidad <= 1)
            throw new Rechazo(Motivo.Conflicto, "Debe quedar un administrador activo.");
    }

    public static Auditoria Auditar(long? autor, Usuario cuenta, DateTime fecha, string accion,
        params (string Campo, string? Antes, string? Despues)[] cambios) => new()
    {
        OperacionId = Guid.NewGuid(), UsuarioId = autor, Cuenta = cuenta, Modulo = "Usuarios",
        RegistradoUtc = fecha, Accion = accion,
        Detalles = cambios.Where(c => c.Antes != c.Despues)
            .Select(c => new AuditoriaDetalle { Campo = c.Campo, Antes = c.Antes, Despues = c.Despues }).ToList()
    };
}
