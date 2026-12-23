namespace Telefonia.Application.UseCases.Marcas.Commands.CrearMarca;

public sealed class CrearMarcaHandler(
    Permisos permisos,
    IUnitOfWork tx,
    IMarcaRepository repo,
    IAuditoriaRepository auditoria,
    TimeProvider reloj) : IHandler<CrearMarcaCommand, MarcaDto>
{
    public async Task<MarcaDto> Handle(CrearMarcaCommand m, CancellationToken ct)
    {
        await tx.IniciarAsync(ct);
        var actor = await permisos.InventarioAsync(true, ct);
        var nombre = Catalogos.Texto(m.Nombre, "Nombre");
        var entidad = new Marca();
        var cambio = Bitacora.Cambio(actor.Id, reloj.GetUtcNow().UtcDateTime, "CrearMarca", Guid.NewGuid(),
            ("Nombre", entidad.Nombre, nombre));
        entidad.Nombre = nombre;
        repo.Agregar(entidad);
        cambio.Marca = entidad;
        if (cambio.Detalles.Count > 0) auditoria.Agregar(cambio);
        await tx.ConfirmarAsync(ct);
        return new MarcaDto(entidad.Id, entidad.Nombre);
    }
}
