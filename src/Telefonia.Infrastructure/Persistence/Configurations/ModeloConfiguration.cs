namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class ModeloConfiguration : IEntityTypeConfiguration<Modelo>
{
    public void Configure(EntityTypeBuilder<Modelo> b)
    {
        b.ToTable("Modelo");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(180);
        b.Property(x => x.Grupo).HasMaxLength(180);
        b.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId);
    }
}
