namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class PrestadorConfiguration : IEntityTypeConfiguration<Prestador>
{
    public void Configure(EntityTypeBuilder<Prestador> b)
    {
        b.ToTable("Prestador");
        b.HasKey(x => x.Id);

    }
}
