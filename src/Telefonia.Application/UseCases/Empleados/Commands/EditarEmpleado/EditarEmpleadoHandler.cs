using RegistroCambio = Telefonia.Domain.Entidades.Auditoria;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Lineas;
using static Telefonia.Application.Rules.Lineas.Vigencias;

namespace Telefonia.Application.UseCases.Empleados.Commands.EditarEmpleado;

public record EditarEmpleadoCommand(long Id, DatosEmpleado Datos, string? Clave) : IEscritura;

public sealed class EditarEmpleadoHandler(Permisos permisos, IEmpleadoRepository empleados,
    IUnitOfWork unidad, IAuditoriaRepository auditoria, TimeProvider reloj)
    : Escritura<EditarEmpleadoCommand>(permisos, unidad, auditoria, reloj, "Empleados", "EditarEmpleado")
{
    protected override async Task Aplicar(EditarEmpleadoCommand m, RegistroCambio a, CancellationToken ct)
    {
        var d = Fichas.Validar(m.Datos);
        if (await empleados.ExisteLegajoAsync(d.Legajo, m.Id, ct)) throw Conflicto("Legajo ya registrado.");
        var entidad = await empleados.BuscarAsync(m.Id, ct) ?? throw Falta("el empleado");
        a.Empleado = entidad;
        a.Detallar("Legajo", entidad.Legajo, d.Legajo);
        a.Detallar("Nombre", entidad.Nombre, d.Nombre);
        a.Detallar("Apellido", entidad.Apellido, d.Apellido);
        a.Detallar("Correo", entidad.Correo, d.Correo);
        a.Detallar("Cargo", entidad.Cargo, d.Cargo);
        a.Detallar("Sector", entidad.Sector, d.Sector);
        a.Detallar("Base", entidad.Base, d.Base);
        a.Detallar("Gerencia", entidad.Gerencia, d.Gerencia);
        a.Detallar("Cabecera", entidad.Cabecera, d.Cabecera);
        entidad.Legajo = d.Legajo;
        entidad.Nombre = d.Nombre;
        entidad.Apellido = d.Apellido;
        entidad.Correo = d.Correo;
        entidad.Cargo = d.Cargo;
        entidad.Sector = d.Sector;
        entidad.Base = d.Base;
        entidad.Gerencia = d.Gerencia;
        entidad.Cabecera = d.Cabecera;
    }
}
