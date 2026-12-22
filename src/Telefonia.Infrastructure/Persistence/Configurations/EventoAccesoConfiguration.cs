namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class EventoAccesoConfiguration : IEntityTypeConfiguration<EventoAcceso>
{
    public void Configure(EntityTypeBuilder<EventoAcceso> b)
    {
        b.ToTable("EventoAcceso");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        b.HasIndex(x => x.RegistradoUtc);
    }
}
