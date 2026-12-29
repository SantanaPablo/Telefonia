using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;
using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;

namespace Telefonia.Application.UseCases.MotivosDevolucion.Commands.EditarMotivoDevolucion;

public record EditarMotivoDevolucionCommand(long Id, DatosMotivo Datos, string? Clave) : IEscritura;

public sealed class EditarMotivoDevolucionHandler(Permisos permisos, IMotivoDevolucionRepository motivos,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<EditarMotivoDevolucionCommand>(permisos, unidad, auditoria, reloj, "MotivosDevolucion", "EditarMotivoDevolucion")
{
    protected override async Task Aplicar(EditarMotivoDevolucionCommand m, RegistroCambio a, CancellationToken ct)
    {
        var motivo = await motivos.BuscarAsync(m.Id, ct) ?? throw Falta("el motivo");
        var nombre = Fichas.Requerido(m.Datos.Nombre);
        a.MotivoDevolucion = motivo;
        a.Detallar("Nombre", motivo.Nombre, nombre);
        motivo.Nombre = nombre;
    }
}
