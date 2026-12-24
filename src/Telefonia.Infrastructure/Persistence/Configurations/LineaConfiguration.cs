namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class LineaConfiguration : IEntityTypeConfiguration<Linea>
{
    public void Configure(EntityTypeBuilder<Linea> b)
    {
        b.ToTable("Linea");
        b.HasKey(x => x.Id);
        b.Property(x => x.Numero).HasMaxLength(10);
        b.HasIndex(x => x.Numero).IsUnique();
    }
}
