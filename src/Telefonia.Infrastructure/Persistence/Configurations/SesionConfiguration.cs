namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class SesionConfiguration : IEntityTypeConfiguration<Sesion>
{
    public void Configure(EntityTypeBuilder<Sesion> b)
    {
        b.ToTable("Sesion");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasIndex(x => new { x.UsuarioId, x.Revocada });
    }
}
