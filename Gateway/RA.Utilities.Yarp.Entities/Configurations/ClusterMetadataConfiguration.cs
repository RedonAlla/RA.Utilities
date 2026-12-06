using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class ClusterMetadataConfiguration : IEntityTypeConfiguration<ClusterMetadataEntity>
{
    public void Configure(EntityTypeBuilder<ClusterMetadataEntity> builder)
    {
        builder.ToTable("ClusterMetadata");
        builder.HasKey(m => m.Id);

        builder
            .Property(m => m.ClusterId)
            .IsRequired();

        builder
            .Property(m => m.Key)
            .IsRequired();

        builder
            .Property(m => m.Value)
            .IsRequired();

        builder
            .HasIndex(m => new { m.ClusterId, m.Key })
            .IsUnique();
    }
}
