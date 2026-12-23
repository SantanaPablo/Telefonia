using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Telefonia.Application.Rules.Inventario;

public record Reintento(string Clave, string Huella)
{
    public static Reintento? Crear(string? clave, string accion, object datos)
    {
        if (string.IsNullOrWhiteSpace(clave)) return null;
        return new(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(clave))),
            Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { accion, datos }))));
    }

    public void Comprobar(Movimiento primero)
    {
        if (primero.Huella != Huella)
            throw new Rechazo(Motivo.Conflicto, "La clave de reintento ya corresponde a otra solicitud.");
    }
}

public static class Operaciones
{
    public static Movimiento Movimiento(Dispositivo equipo, long actor, DateTime ahora, Guid operacion,
        int fila, string tipo, string? motivo, EstadoEquipo? anterior, Reintento? reintento) => new()
    {
        Dispositivo = equipo, FechaUtc = ahora, UsuarioId = actor, Fila = fila, Tipo = tipo,
        OperacionId = operacion, Motivo = motivo, EstadoAnterior = (byte?)anterior, EstadoNuevo = equipo.EstadoOperativo,
        ClaveReintento = fila == 1 ? reintento?.Clave : null, Huella = fila == 1 ? reintento?.Huella : null
    };

    public static ResultadoEquipo Resultado(Movimiento movimiento, Usuario actor) =>
        new(movimiento.Fila, Disponibilidad.Ficha(movimiento.Dispositivo, actor), Disponibilidad.Proyectar(movimiento));
}
