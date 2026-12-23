namespace Telefonia.Application.UseCases.Modelos.Commands.ModificarModelo;

public sealed record ModificarModeloCommand(long Id, long MarcaId, string Nombre, string Grupo);
