namespace Telefonia.Application.Rules.Inventario;

public sealed class RevisionRechazada(RevisionLote revision, bool conflicto) : Exception("Revisá las filas indicadas.")
{
    public RevisionLote Revision { get; } = revision;
    public bool Conflicto { get; } = conflicto;
}
