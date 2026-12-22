namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class AuditoriaDetalleConfiguration : IEntityTypeConfiguration<AuditoriaDetalle>
{
    public void Configure(EntityTypeBuilder<AuditoriaDetalle> b)
    {
        b.ToTable("AuditoriaDetalle");
        b.HasKey(x => x.Id);
        b.Property(x => x.Campo).HasMaxLength(64);
    }
}
