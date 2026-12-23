namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class MarcaConfiguration : IEntityTypeConfiguration<Marca>
{
    public void Configure(EntityTypeBuilder<Marca> b)
    {
        b.ToTable("Marca");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(180);
    }
}
