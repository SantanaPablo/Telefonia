namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class DispositivoConfiguration : IEntityTypeConfiguration<Dispositivo>
{
    public void Configure(EntityTypeBuilder<Dispositivo> b)
    {
        b.ToTable("Dispositivo");
        b.HasKey(x => x.Id);
        b.HasOne<Empleado>().WithMany().HasForeignKey(x => x.TitularParticularId);
        b.HasOne(x => x.Modelo).WithMany().HasForeignKey(x => x.ModeloId);
        b.Property(x => x.ImeiPrincipal).HasMaxLength(15);
        b.Property(x => x.ImeiSecundario).HasMaxLength(15);
        // Connector/NET devuelve DateTime para columnas DATE.
        b.Property(x => x.FechaClaro).HasColumnType("date").HasConversion(
            fecha => fecha.HasValue ? fecha.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
            valor => valor.HasValue ? DateOnly.FromDateTime(valor.Value) : (DateOnly?)null);
        b.HasIndex(x => x.ImeiPrincipal).IsUnique();
        b.HasIndex(x => x.ImeiSecundario).IsUnique();
        b.Property(x => x.Version).IsConcurrencyToken();
        b.HasIndex(x => new { x.EstadoOperativo, x.UsoPermitido });
    }
}
