using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Lineas.Commands.CambiarEstadoLinea;

public record CambiarEstadoLineaCommand(long Id, CambioEstadoLinea Datos, string? Clave) : IEscritura;

public sealed class CambiarEstadoLineaHandler(Permisos permisos, ILineaRepository lineas,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<CambiarEstadoLineaCommand>(permisos, unidad, auditoria, reloj, "Lineas", "CambiarEstadoLinea")
{
    protected override async Task Aplicar(CambiarEstadoLineaCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos;
        var linea = await lineas.BuscarAsync(m.Id, ct) ?? throw Falta("la línea");
        ExigirCorporativa(linea);
        a.Linea = linea;
        ValidarEstado(d.EstadoServicio);
        a.Detallar("EstadoServicio", (EstadoServicio)linea.EstadoServicio, d.EstadoServicio);
        linea.EstadoServicio = (byte)d.EstadoServicio;
    }
}
