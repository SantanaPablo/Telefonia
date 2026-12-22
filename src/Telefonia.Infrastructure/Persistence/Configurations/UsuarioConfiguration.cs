namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("Usuario");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Rol).WithMany().HasForeignKey(x => x.RolId);
        b.Property(x => x.LegajoNormalizado).HasMaxLength(768).UseCollation("utf8mb4_bin");
        b.Property(x => x.CorreoNormalizado).HasMaxLength(768).UseCollation("utf8mb4_bin");
        b.HasIndex(x => x.LegajoNormalizado).IsUnique();
        b.HasIndex(x => x.CorreoNormalizado).IsUnique();
    }
}
