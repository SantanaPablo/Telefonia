namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> b)
    {
        b.ToTable("Auditoria");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.MotivoDevolucion).WithMany().HasForeignKey(x => x.MotivoDevolucionId);
        b.HasOne(x => x.Entrega).WithMany().HasForeignKey(x => x.EntregaId);
        b.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        b.Property(x => x.CuentaId).HasColumnName("Referencia");
        b.HasOne(x => x.Cuenta).WithMany().HasForeignKey(x => x.CuentaId);
        b.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId);
        b.HasOne(x => x.Modelo).WithMany().HasForeignKey(x => x.ModeloId);
        b.HasOne(x => x.Dispositivo).WithMany().HasForeignKey(x => x.DispositivoId);
        b.HasMany(x => x.Detalles).WithOne().HasForeignKey(x => x.AuditoriaId);
        b.HasIndex(x => x.OperacionId);
        b.Property(x => x.ClaveReintento).HasMaxLength(64);
        b.Property(x => x.Huella).HasMaxLength(64);
        b.HasIndex(x => x.UsuarioId);
        b.HasIndex(x => new { x.UsuarioId, x.ClaveReintento }).IsUnique();
        b.HasOne(x => x.Empleado).WithMany().HasForeignKey(x => x.EmpleadoId);
        b.HasOne(x => x.Prestador).WithMany().HasForeignKey(x => x.PrestadorId);
        b.HasOne(x => x.Plan).WithMany().HasForeignKey(x => x.PlanId);
        b.HasOne(x => x.Linea).WithMany().HasForeignKey(x => x.LineaId);
        b.HasIndex(x => x.RegistradoUtc);
    }
}
