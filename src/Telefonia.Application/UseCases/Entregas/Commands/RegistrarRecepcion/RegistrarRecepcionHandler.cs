using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Lineas;

namespace Telefonia.Application.UseCases.Entregas.Commands.RegistrarRecepcion;

public record RegistrarRecepcionCommand(long Id, Recepcion Datos, string? Clave) : IEscritura;

public sealed class RegistrarRecepcionHandler(Permisos permisos, IUnitOfWork unidad, IAuditoriaRepository auditoria,
    TimeProvider reloj, IEntregaRepository entregas, PreparacionEntrega preparacion)
    : ConfirmarEntregas<RegistrarRecepcionCommand>(permisos, unidad, auditoria, reloj, entregas, preparacion, "RegistrarRecepcion")
{
    protected override long? EntregaParaRecibir(RegistrarRecepcionCommand m) => m.Id;

    protected override LoteEntregas Solicitud(RegistrarRecepcionCommand m, Entrega? despacho)
    {
        var envio = despacho!;
        if (Rules.Lineas.Vigencias.Instante(m.Datos.FechaRecepcion) < envio.FechaSalida)
            throw new Rechazo(Motivo.Conflicto, "La recepción no puede preceder al envío.");
        var recepcion = new Salida(envio.EmpleadoId, (Modalidad)envio.Modalidad, m.Datos.FechaRecepcion,
            DispositivoId: envio.DispositivoId, LineaId: envio.LineaId, UsoAnteriorId: envio.UsoAnteriorId,
            AnteriorId: envio.AnteriorId, ReceptorId: m.Datos.ReceptorId, ReceptorExterno: m.Datos.ReceptorExterno);
        return new(1, [recepcion]);
    }
}
