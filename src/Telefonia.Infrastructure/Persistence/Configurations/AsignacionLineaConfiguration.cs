namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class AsignacionLineaConfiguration : IEntityTypeConfiguration<AsignacionLinea>
{
    public void Configure(EntityTypeBuilder<AsignacionLinea> b)
    {
        b.ToTable("AsignacionLinea");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.LineaId, x.Desde }).IsUnique();
        b.Property(x => x.Desde).HasPrecision(6);
        b.Property(x => x.Hasta).HasPrecision(6);
        b.HasOne<Linea>().WithMany(x => x.Asignaciones).HasForeignKey(x => x.LineaId);
        b.HasOne(x => x.Empleado).WithMany().HasForeignKey(x => x.EmpleadoId);
    }
}
