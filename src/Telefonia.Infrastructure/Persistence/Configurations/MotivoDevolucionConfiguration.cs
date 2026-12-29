namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class MotivoDevolucionConfiguration : IEntityTypeConfiguration<MotivoDevolucion>
{
    public void Configure(EntityTypeBuilder<MotivoDevolucion> b)
    {
        b.ToTable("MotivoDevolucion");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).IsRequired();
    }
}
