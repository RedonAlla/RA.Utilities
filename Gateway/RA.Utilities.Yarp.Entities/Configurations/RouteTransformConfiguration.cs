using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteTransformConfiguration : IEntityTypeConfiguration<RouteTransformEntity>
{
    public void Configure(EntityTypeBuilder<RouteTransformEntity> builder)
    {
        builder.ToTable("RouteTransforms");
        builder.HasKey(t => t.Id);

        builder
          .Property(t => t.RouteId)
          .IsRequired();

        builder
          .Property(t => t.Position)
          .IsRequired();

        builder
          .Property(t => t.Key)
          .IsRequired();

        builder
          .Property(t => t.Value)
          .IsRequired();

        builder
          .HasIndex(t => new { t.RouteId, t.Position, t.Key })
          .IsUnique();
    }
}
