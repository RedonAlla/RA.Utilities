using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class ForwarderRequestConfiguration : IEntityTypeConfiguration<ForwarderRequestEntity>
{
    public void Configure(EntityTypeBuilder<ForwarderRequestEntity> builder)
    {
        builder.ToTable("ForwarderRequests");
        builder.HasKey(r => r.Id);

        builder
            .Property(r => r.ClusterId)
            .IsRequired();

        builder
            .Property(r => r.Version)
            .HasMaxLength(ForwarderRequestConstants.VersionMaxLength);
    }
}
