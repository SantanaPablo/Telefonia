namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class UsoLineaEquipoConfiguration : IEntityTypeConfiguration<UsoLineaEquipo>
{
    public void Configure(EntityTypeBuilder<UsoLineaEquipo> b)
    {
        b.ToTable("UsoLineaEquipo");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.LineaId, x.Desde }).IsUnique();
        b.Property(x => x.Desde).HasPrecision(6);
        b.Property(x => x.Hasta).HasPrecision(6);
        b.HasOne(x => x.Linea).WithMany(x => x.Usos).HasForeignKey(x => x.LineaId);
        b.HasOne(x => x.Dispositivo).WithMany(x => x.Usos).HasForeignKey(x => x.DispositivoId);
    }
}
