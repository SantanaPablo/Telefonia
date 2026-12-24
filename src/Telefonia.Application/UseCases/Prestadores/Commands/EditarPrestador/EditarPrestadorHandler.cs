using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Prestadores.Commands.EditarPrestador;

public record EditarPrestadorCommand(long Id, DatosPrestador Datos, string? Clave) : IEscritura;

public sealed class EditarPrestadorHandler(Permisos permisos, IPrestadorRepository prestadores,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<EditarPrestadorCommand>(permisos, unidad, auditoria, reloj, "Prestadores", "EditarPrestador")
{
    protected override async Task Aplicar(EditarPrestadorCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos with { Nombre = Fichas.Requerido(m.Datos.Nombre) };
        var entidad = await prestadores.BuscarAsync(m.Id, ct) ?? throw Falta("el prestador");
        a.Prestador = entidad;
        a.Detallar("Nombre", entidad.Nombre, d.Nombre);
        entidad.Nombre = d.Nombre;
    }
}
