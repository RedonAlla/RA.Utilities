using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class ActiveHealthCheckConfiguration : IEntityTypeConfiguration<ActiveHealthCheckEntity>
{
    public void Configure(EntityTypeBuilder<ActiveHealthCheckEntity> builder)
    {
        builder.ToTable("ActiveHealthChecks");
        builder.HasKey(a => a.Id);

        builder
            .Property(a => a.Policy)
            .HasMaxLength(ActiveHealthCheckConstants.PolicyMaxLength);

        builder
            .Property(a => a.Path)
            .HasMaxLength(ActiveHealthCheckConstants.PathMaxLength);

        builder
            .Property(a => a.Query)
            .HasMaxLength(ActiveHealthCheckConstants.QueryMaxLength);
    }
}
