namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class TraspasoLineaConfiguration : IEntityTypeConfiguration<TraspasoLinea>
{
    public void Configure(EntityTypeBuilder<TraspasoLinea> b)
    {
        b.ToTable("TraspasoLinea");
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.OperacionId);
        b.HasIndex(x => x.LineaId).IsUnique();
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne<Linea>().WithMany().HasForeignKey(x => x.LineaId);
        b.HasOne<AsignacionLinea>().WithMany().HasForeignKey(x => x.AsignacionId);
        b.HasOne<Empleado>().WithMany().HasForeignKey(x => x.DestinatarioId);
    }
}
