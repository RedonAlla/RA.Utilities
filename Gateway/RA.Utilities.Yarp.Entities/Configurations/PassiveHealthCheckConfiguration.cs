using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class PassiveHealthCheckConfiguration : IEntityTypeConfiguration<PassiveHealthCheckEntity>
{
    public void Configure(EntityTypeBuilder<PassiveHealthCheckEntity> builder)
    {
        builder.ToTable("PassiveHealthChecks");
        builder.HasKey(p => p.Id);

        builder
            .Property(p => p.Policy)
            .HasMaxLength(PassiveHealthCheckConstants.PolicyMaxLength);
    }
}
