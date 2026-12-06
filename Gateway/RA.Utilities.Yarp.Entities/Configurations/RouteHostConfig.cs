using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteHostConfig : IEntityTypeConfiguration<RouteHostEntity>
{
    public void Configure(EntityTypeBuilder<RouteHostEntity> builder)
    {
        builder.ToTable("RouteHosts");
        builder.HasKey(h => h.Id);

        builder
            .Property(h => h.Host)
            .HasMaxLength(RouteHostConstants.HostMaxLength)
            .IsRequired();
    }
}
