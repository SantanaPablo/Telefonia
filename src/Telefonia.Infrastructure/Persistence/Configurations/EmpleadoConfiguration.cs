namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class EmpleadoConfiguration : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> b)
    {
        b.ToTable("Empleado");
        b.HasKey(x => x.Id);
        b.Property(x => x.Legajo).HasMaxLength(191);
        b.HasIndex(x => x.Legajo).IsUnique();
    }
}
