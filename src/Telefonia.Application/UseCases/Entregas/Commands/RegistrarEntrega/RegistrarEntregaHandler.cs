using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Commands.RegistrarEntrega;

public record RegistrarEntregaCommand(Salida Datos, string? Clave) : IEscritura;

public sealed class RegistrarEntregaHandler(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, IEntregaRepository entregas, PreparacionEntrega preparacion)
    : ConfirmarEntregas<RegistrarEntregaCommand>(permisos, unidad, auditoria, reloj, entregas, preparacion, "RegistrarEntrega")
{
    protected override LoteEntregas Solicitud(RegistrarEntregaCommand m, Entrega? despacho)
    {
        if (m.Datos.Medio != MedioEntrega.EnMano) throw ReglasEntrega.Invalido("Usá el trámite de despacho.");
        return new(1, [m.Datos]);
    }
}
