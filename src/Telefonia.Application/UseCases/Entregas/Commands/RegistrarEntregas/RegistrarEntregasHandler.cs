using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Commands.RegistrarEntregas;

public record RegistrarEntregasCommand(LoteEntregas Datos, string? Clave) : IEscritura;

public sealed class RegistrarEntregasHandler(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, IEntregaRepository entregas, PreparacionEntrega preparacion)
    : ConfirmarEntregas<RegistrarEntregasCommand>(permisos, unidad, auditoria, reloj, entregas, preparacion, "RegistrarEntregas")
{
    protected override LoteEntregas Solicitud(RegistrarEntregasCommand m, Entrega? despacho)
    {
        return m.Datos;
    }
}
