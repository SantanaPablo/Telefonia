namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class MovimientoConfiguration : IEntityTypeConfiguration<Movimiento>
{
    public void Configure(EntityTypeBuilder<Movimiento> b)
    {
        b.ToTable("Movimiento");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Entrega).WithMany().HasForeignKey(x => x.EntregaId);
        b.HasOne(x => x.Dispositivo).WithMany(x => x.Movimientos).HasForeignKey(x => x.DispositivoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasIndex(x => new { x.DispositivoId, x.FechaUtc });
        b.HasIndex(x => new { x.OperacionId, x.Fila }).IsUnique();
        b.Property(x => x.ClaveReintento).HasMaxLength(64);
        b.Property(x => x.Huella).HasMaxLength(64);
        b.HasIndex(x => new { x.UsuarioId, x.ClaveReintento }).IsUnique();
    }
}
