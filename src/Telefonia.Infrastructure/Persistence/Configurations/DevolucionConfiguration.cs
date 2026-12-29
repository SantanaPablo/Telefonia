namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class DevolucionConfiguration : IEntityTypeConfiguration<Devolucion>
{
    public void Configure(EntityTypeBuilder<Devolucion> b)
    {
        b.ToTable("Devolucion");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.OperacionId);
        b.HasIndex(x => x.AsignacionId).IsUnique();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne<Dispositivo>().WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasOne<AsignacionDispositivo>().WithMany().HasForeignKey(x => x.AsignacionId);
        b.HasOne<MotivoDevolucion>().WithMany().HasForeignKey(x => x.MotivoId);
    }
}
