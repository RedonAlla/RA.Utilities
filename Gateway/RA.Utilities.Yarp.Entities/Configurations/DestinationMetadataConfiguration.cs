using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class DestinationMetadataConfiguration : IEntityTypeConfiguration<DestinationMetadataEntity>
{
    public void Configure(EntityTypeBuilder<DestinationMetadataEntity> builder)
    {
        builder.ToTable("DestinationMetadata");
        builder.HasKey(m => m.Id);

        builder
            .Property(m => m.DestinationId)
            .IsRequired();

        builder
            .Property(m => m.Key)
            .IsRequired();

        builder
            .Property(m => m.Value)
            .IsRequired();

        builder
            .HasIndex(m => new { m.DestinationId, m.Key })
            .IsUnique();
    }
}
