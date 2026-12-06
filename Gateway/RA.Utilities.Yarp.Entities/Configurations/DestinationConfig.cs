using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class DestinationConfig : IEntityTypeConfiguration<DestinationEntity>
{
    public void Configure(EntityTypeBuilder<DestinationEntity> builder)
    {
        builder.ToTable("Destinations");
        builder.HasKey(d => d.Id);

        builder
            .Property(d => d.ClusterId)
            .IsRequired();

        builder
            .Property(d => d.Address)
            .IsRequired();

        builder
            .Property(d => d.Address)
            .HasMaxLength(DestinationConstants.AddressMaxLength);

        builder
            .Property(d => d.Health)
            .HasMaxLength(DestinationConstants.HealthMaxLength);

        builder
            .Property(d => d.Host)
            .HasMaxLength(DestinationConstants.HostMaxLength);

        builder
            .HasMany(d => d.Metadata)
            .WithOne(m => m.Destination)
            .HasForeignKey(m => m.DestinationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
