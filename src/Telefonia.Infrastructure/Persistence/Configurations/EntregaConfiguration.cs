namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class EntregaConfiguration : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> b)
    {
        b.ToTable("Entrega");
        b.HasKey(x => x.Id);
        b.HasOne<AsignacionDispositivo>().WithMany().HasForeignKey(x => x.AsignacionAnteriorId);
        b.HasIndex(x => x.AsignacionAnteriorId).IsUnique();
        b.HasIndex(x => new { x.OperacionId, x.Fila }).IsUnique();
        b.HasIndex(x => x.FechaSalida);
        b.Property(x => x.FechaSalida).HasPrecision(6);
        b.Property(x => x.FechaRecepcion).HasPrecision(6);
        b.HasOne(x => x.Empleado).WithMany().HasForeignKey(x => x.EmpleadoId);
        b.HasOne(x => x.Receptor).WithMany().HasForeignKey(x => x.ReceptorId);
        b.HasOne(x => x.Dispositivo).WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasOne(x => x.Anterior).WithMany().HasForeignKey(x => x.AnteriorId);
        b.HasOne(x => x.Linea).WithMany().HasForeignKey(x => x.LineaId);
        b.HasOne<UsoLineaEquipo>().WithMany().HasForeignKey(x => x.UsoAnteriorId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.RecibidoPorId);
    }
}

internal sealed class AsignacionDispositivoConfiguration : IEntityTypeConfiguration<AsignacionDispositivo>
{
    public void Configure(EntityTypeBuilder<AsignacionDispositivo> b)
    {
        b.ToTable("AsignacionDispositivo");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.DispositivoId, x.Desde }).IsUnique();
        b.Property(x => x.Desde).HasPrecision(6);
        b.Property(x => x.Hasta).HasPrecision(6);
        b.HasOne(x => x.Entrega).WithOne(x => x.Asignacion).HasForeignKey<AsignacionDispositivo>(x => x.EntregaId);
        b.HasOne(x => x.Empleado).WithMany().HasForeignKey(x => x.EmpleadoId);
        b.HasOne(x => x.Dispositivo).WithMany(x => x.Asignaciones).HasForeignKey(x => x.DispositivoId);
    }
}
