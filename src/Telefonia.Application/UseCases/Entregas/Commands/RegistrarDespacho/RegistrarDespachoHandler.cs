using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Commands.RegistrarDespacho;

public record RegistrarDespachoCommand(Salida Datos, string? Clave) : IEscritura;

public sealed class RegistrarDespachoHandler(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, IEntregaRepository entregas, PreparacionEntrega preparacion)
    : ConfirmarEntregas<RegistrarDespachoCommand>(permisos, unidad, auditoria, reloj, entregas, preparacion, "RegistrarDespacho")
{
    protected override LoteEntregas Solicitud(RegistrarDespachoCommand m, Entrega? despacho)
    {
        if (m.Datos.Medio == MedioEntrega.EnMano) throw ReglasEntrega.Invalido("Indicá el medio de envío.");
        return new(1, [m.Datos]);
    }
}
