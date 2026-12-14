using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteHeaderConfig : IEntityTypeConfiguration<RouteHeaderEntity>
{
    public void Configure(EntityTypeBuilder<RouteHeaderEntity> builder)
    {
        builder.ToTable("RouteHeaders");
        builder.HasKey(h => h.Id);

        builder
            .Property(h => h.Name)
            .HasMaxLength(RouteHeaderConstants.NameMaxLength)
            .IsRequired();

        builder
            .HasIndex(h => new { h.RouteMatchId, h.Name })
            .IsUnique();
    }
}
