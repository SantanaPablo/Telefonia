namespace Telefonia.Application.Rules.Inventario;

public static class Bitacora
{
    public static Auditoria Cambio(long autor, DateTime ahora, string accion, Guid operacion,
        params (string Campo, string? Antes, string? Despues)[] cambios) => new()
    {
        UsuarioId = autor, RegistradoUtc = ahora, Accion = accion, Modulo = "Inventario",
        OperacionId = operacion,
        Detalles = cambios.Where(c => c.Antes != c.Despues)
            .Select(c => new AuditoriaDetalle { Campo = c.Campo, Antes = c.Antes, Despues = c.Despues }).ToList()
    };
}
