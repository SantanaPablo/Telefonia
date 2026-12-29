using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.Devoluciones.Commands.RegistrarDevolucion;

public record RegistrarDevolucionCommand(FilaDevolucion Datos, string? Clave) : IEscritura;

public sealed class RegistrarDevolucionHandler(Permisos permisos, RecepcionEquipo recepcion,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarDevolucionCommand, ResultadoCierre>(permisos, unidad, auditoria, reloj, "Devoluciones", "RegistrarDevolucion")
{
    protected override async Task<ResultadoCierre> Resultado(RegistrarDevolucionCommand m, RegistroCambio a, CancellationToken ct)
    {
        return await recepcion.ResultadoAsync(a.OperacionId, ct);
    }

    protected override async Task Aplicar(RegistrarDevolucionCommand m, RegistroCambio a, CancellationToken ct)
    {
        var fila = await recepcion.RevisarAsync(m.Datos, ct);
        recepcion.Aplicar(fila, a, 1);
    }
}
