namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class IncidenteDispositivoConfiguration : IEntityTypeConfiguration<IncidenteDispositivo>
{
    public void Configure(EntityTypeBuilder<IncidenteDispositivo> b)
    {
        b.ToTable("IncidenteDispositivo");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.OperacionId);
        b.HasIndex(x => x.AsignacionId).IsUnique();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne<Dispositivo>().WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasOne<AsignacionDispositivo>().WithMany().HasForeignKey(x => x.AsignacionId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.RecuperadoPorId);
    }
}
