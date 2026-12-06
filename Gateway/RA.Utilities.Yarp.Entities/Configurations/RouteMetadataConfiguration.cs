using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteMetadataConfiguration : IEntityTypeConfiguration<RouteMetadataEntity>
{
    public void Configure(EntityTypeBuilder<RouteMetadataEntity> builder)
    {
        builder.ToTable("RouteMetadata");
        builder.HasKey(m => m.Id);

        builder
            .Property(m => m.RouteId)
            .IsRequired();

        builder
            .Property(m => m.Key)
            .IsRequired();

        builder
            .Property(m => m.Value)
            .IsRequired();

        builder
            .HasIndex(m => new { m.RouteId, m.Key })
            .IsUnique();
    }
}
