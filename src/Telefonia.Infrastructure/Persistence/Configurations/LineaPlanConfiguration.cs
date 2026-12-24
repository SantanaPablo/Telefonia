namespace Telefonia.Infrastructure.Persistence.Configurations;

internal sealed class LineaPlanConfiguration : IEntityTypeConfiguration<LineaPlan>
{
    public void Configure(EntityTypeBuilder<LineaPlan> b)
    {
        b.ToTable("LineaPlan");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.LineaId, x.Desde }).IsUnique();
        b.Property(x => x.Desde).HasPrecision(6);
        b.Property(x => x.Hasta).HasPrecision(6);
        b.HasOne<Linea>().WithMany(x => x.Planes).HasForeignKey(x => x.LineaId);
        b.HasOne(x => x.Plan).WithMany().HasForeignKey(x => x.PlanId);
    }
}
