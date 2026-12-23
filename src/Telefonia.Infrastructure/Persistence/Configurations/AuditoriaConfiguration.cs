namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> b)
    {
        b.ToTable("Auditoria");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        b.Property(x => x.CuentaId).HasColumnName("Referencia");
        b.HasOne(x => x.Cuenta).WithMany().HasForeignKey(x => x.CuentaId);
        b.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId);
        b.HasOne(x => x.Modelo).WithMany().HasForeignKey(x => x.ModeloId);
        b.HasOne(x => x.Dispositivo).WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(x => x.AuditoriaId);
        b.HasIndex(x => x.OperacionId);
        b.HasIndex(x => x.RegistradoUtc);
    }
}
