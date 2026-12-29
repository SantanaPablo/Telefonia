using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.MotivosDevolucion.Commands.RegistrarMotivoDevolucion;

public record RegistrarMotivoDevolucionCommand(DatosMotivo Datos, string? Clave) : IEscritura;

public sealed class RegistrarMotivoDevolucionHandler(Permisos permisos, IMotivoDevolucionRepository motivos,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarMotivoDevolucionCommand>(permisos, unidad, auditoria, reloj, "MotivosDevolucion", "RegistrarMotivoDevolucion")
{
    protected override Task Aplicar(RegistrarMotivoDevolucionCommand m, RegistroCambio a, CancellationToken ct)
    {
        var motivo = new MotivoDevolucion { Nombre = Fichas.Requerido(m.Datos.Nombre) };
        motivos.Agregar(motivo);
        a.MotivoDevolucion = motivo;
        a.Detallar("Nombre", null, motivo.Nombre);
        return Task.CompletedTask;
    }
}
