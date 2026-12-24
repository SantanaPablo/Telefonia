using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Commands.RegistrarEmpleado;

public record RegistrarEmpleadoCommand(DatosEmpleado Datos, string? Clave) : IEscritura;

public sealed class RegistrarEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<RegistrarEmpleadoCommand>(permisos, unidad, auditoria, reloj, "Empleados", "RegistrarEmpleado")
{
    protected override async Task Aplicar(RegistrarEmpleadoCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = Fichas.Validar(m.Datos);
        if (await empleados.ExisteLegajoAsync(d.Legajo, 0, ct)) throw Conflicto("Legajo ya registrado.");
        var entidad = new Empleado { Activo = true };
        a.Empleado = entidad;
        a.Detallar("Legajo", null, d.Legajo);
        a.Detallar("Nombre", null, d.Nombre);
        a.Detallar("Apellido", null, d.Apellido);
        a.Detallar("Correo", null, d.Correo);
        a.Detallar("Cargo", null, d.Cargo);
        a.Detallar("Sector", null, d.Sector);
        a.Detallar("Base", null, d.Base);
        a.Detallar("Gerencia", null, d.Gerencia);
        a.Detallar("Cabecera", null, d.Cabecera);
        entidad.Legajo = d.Legajo;
        entidad.Nombre = d.Nombre;
        entidad.Apellido = d.Apellido;
        entidad.Correo = d.Correo;
        entidad.Cargo = d.Cargo;
        entidad.Sector = d.Sector;
        entidad.Base = d.Base;
        entidad.Gerencia = d.Gerencia;
        entidad.Cabecera = d.Cabecera;
        empleados.Agregar(entidad);
    }
}
