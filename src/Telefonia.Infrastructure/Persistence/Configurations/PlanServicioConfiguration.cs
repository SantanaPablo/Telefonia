namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class PlanServicioConfiguration : IEntityTypeConfiguration<PlanServicio>
{
    public void Configure(EntityTypeBuilder<PlanServicio> b)
    {
        b.ToTable("PlanServicio");
        b.HasKey(x => x.Id);
        b.HasOne(x => x.Prestador).WithMany().HasForeignKey(x => x.PrestadorId);
    }
}
