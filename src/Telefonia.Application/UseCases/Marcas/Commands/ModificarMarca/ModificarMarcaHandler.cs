namespace Telefonia.Application.UseCases.Marcas.Commands.ModificarMarca;

public sealed class ModificarMarcaHandler(
    Permisos permisos,
    IUnitOfWork tx,
    IMarcaRepository repo,
    IAuditoriaRepository auditoria,
    TimeProvider reloj) : IHandler<ModificarMarcaCommand, MarcaDto>
{
    public async Task<MarcaDto> Handle(ModificarMarcaCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        var nombre = Catalogos.Texto(m.Nombre, "Nombre");
        var entidad = await repo.BuscarAsync(m.Id, ct)
            ?? throw new Rechazo(Motivo.Inexistente, "Marca inexistente.");
        var cambio = Bitacora.Cambio(actor.Id, reloj.GetUtcNow().UtcDateTime, "ModificarMarca", Guid.NewGuid(),
            ("Nombre", entidad.Nombre, nombre));
        entidad.Nombre = nombre;
        cambio.Marca = entidad;
        if (cambio.Detalles.Count > 0) auditoria.Agregar(cambio);
        await tx.ConfirmarAsync(ct);
        return new MarcaDto(entidad.Id, entidad.Nombre);
    }
}
