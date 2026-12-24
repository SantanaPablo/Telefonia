using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Prestadores.Commands.RegistrarPrestador;

public record RegistrarPrestadorCommand(DatosPrestador Datos, string? Clave) : IEscritura;

public sealed class RegistrarPrestadorHandler(Permisos permisos, IPrestadorRepository prestadores,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarPrestadorCommand>(permisos, unidad, auditoria, reloj, "Prestadores", "RegistrarPrestador")
{
    protected override async Task Aplicar(RegistrarPrestadorCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = m.Datos with { Nombre = Fichas.Requerido(m.Datos.Nombre) };
        var entidad = new Prestador();
        a.Prestador = entidad;
        a.Detallar("Nombre", null, d.Nombre);
        entidad.Nombre = d.Nombre;
        prestadores.Agregar(entidad);
    }
}
