namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class TraspasoDispositivoConfiguration : IEntityTypeConfiguration<TraspasoDispositivo>
{
    public void Configure(EntityTypeBuilder<TraspasoDispositivo> b)
    {
        b.ToTable("TraspasoDispositivo");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.OperacionId);
        b.HasIndex(x => x.DispositivoId).IsUnique();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne<Dispositivo>().WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasOne<AsignacionDispositivo>().WithMany().HasForeignKey(x => x.AsignacionId);
        b.HasOne<Empleado>().WithMany().HasForeignKey(x => x.DestinatarioId);
    }
}
