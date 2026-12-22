namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> b)
    {
        b.ToTable("Auditoria");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasOne(x => x.Cuenta).WithMany().HasForeignKey(x => x.Referencia);
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(x => x.AuditoriaId);
        b.HasIndex(x => x.OperacionId).IsUnique();
        b.HasIndex(x => x.RegistradoUtc);
    }
}
