using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class HealthCheckConfiguration : IEntityTypeConfiguration<HealthCheckEntity>
{
    public void Configure(EntityTypeBuilder<HealthCheckEntity> builder)
    {
        builder.ToTable("HealthChecks");
        builder.HasKey(h => h.Id);

        builder
            .Property(h => h.ClusterId)
            .IsRequired();

        builder
            .HasOne(h => h.Passive)
            .WithOne(p => p.HealthCheck)
            .HasForeignKey<PassiveHealthCheckEntity>(p => p.HealthCheckId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(h => h.Active)
            .WithOne(a => a.HealthCheck)
            .HasForeignKey<ActiveHealthCheckEntity>(a => a.HealthCheckId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(h => h.AvailableDestinationsPolicy)
            .HasMaxLength(HealthCheckConstants.AvailableDestinationsPolicyMaxLength);
    }
}
