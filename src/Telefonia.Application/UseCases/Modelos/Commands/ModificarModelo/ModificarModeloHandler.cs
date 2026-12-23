namespace Telefonia.Application.UseCases.Modelos.Commands.ModificarModelo;

public sealed class ModificarModeloHandler(
    Permisos permisos,
    IUnitOfWork tx,
    IModeloRepository repo,
    IMarcaRepository marcas,
    IAuditoriaRepository auditoria,
    TimeProvider reloj) : IHandler<ModificarModeloCommand, ModeloDto>
{
    public async Task<ModeloDto> Handle(ModificarModeloCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        var nombre = Catalogos.Texto(m.Nombre, "Nombre");
        var grupo = Catalogos.Texto(m.Grupo, "Grupo");
        var marca = await marcas.BuscarAsync(m.MarcaId, ct)
            ?? throw new Rechazo(Motivo.Invalido, "Marca inexistente.");
        var entidad = await repo.BuscarAsync(m.Id, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Modelo inexistente.");
        var cambio = Bitacora.Cambio(actor.Id, reloj.GetUtcNow().UtcDateTime, "ModificarModelo", Guid.NewGuid(),
            ("Nombre", entidad.Nombre, nombre),
            ("MarcaId", entidad.MarcaId.ToString(), marca.Id.ToString()), ("Grupo", entidad.Grupo, grupo));
        entidad.Nombre = nombre;
        entidad.Marca = marca;
        entidad.Grupo = grupo;
        cambio.Modelo = entidad;
        if (cambio.Detalles.Count > 0) auditoria.Agregar(cambio);
        await tx.ConfirmarAsync(ct);
        return Catalogos.Proyectar(entidad);
    }
}
