namespace Telefonia.Application.UseCases.Modelos.Commands.CrearModelo;

public sealed class CrearModeloHandler(
    Permisos permisos,
    IUnitOfWork tx,
    IModeloRepository repo,
    IMarcaRepository marcas,
    IAuditoriaRepository auditoria,
    TimeProvider reloj) : IHandler<CrearModeloCommand, ModeloDto>
{
    public async Task<ModeloDto> Handle(CrearModeloCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        var nombre = Catalogos.Texto(m.Nombre, "Nombre");
        var grupo = Catalogos.Texto(m.Grupo, "Grupo");
        var marca = await marcas.BuscarAsync(m.MarcaId, ct)
            ?? throw new Rechazo(Motivo.Invalido, "Marca inexistente.");
        var entidad = new Modelo();
        var cambio = Bitacora.Cambio(actor.Id, reloj.GetUtcNow().UtcDateTime, "CrearModelo", Guid.NewGuid(),
            ("Nombre", entidad.Nombre, nombre),
            ("MarcaId", null, marca.Id.ToString()), ("Grupo", entidad.Grupo, grupo));
        entidad.Nombre = nombre;
        entidad.Marca = marca;
        entidad.Grupo = grupo;
        repo.Agregar(entidad);
        cambio.Modelo = entidad;
        if (cambio.Detalles.Count > 0) auditoria.Agregar(cambio);
        await tx.ConfirmarAsync(ct);
        return Catalogos.Proyectar(entidad);
    }
}
