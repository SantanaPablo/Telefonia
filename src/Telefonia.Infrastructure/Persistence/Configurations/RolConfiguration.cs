namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> b)
    {
        b.ToTable("Rol");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(32);
        b.HasIndex(x => x.Nombre).IsUnique();
        b.HasData(new Rol { Id = 1, Nombre = "Administrador" },
            new Rol { Id = 2, Nombre = "Operador" }, new Rol { Id = 3, Nombre = "Consulta" });
    }
}
