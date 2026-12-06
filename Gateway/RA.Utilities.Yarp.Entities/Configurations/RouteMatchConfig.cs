using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteMatchConfig : IEntityTypeConfiguration<RouteMatchEntity>
{
    public void Configure(EntityTypeBuilder<RouteMatchEntity> builder)
    {
        builder.ToTable("RouteMatches");
        builder.HasKey(m => m.Id);

        builder
            .HasMany(m => m.QueryParameters)
            .WithOne(p => p.RouteMatch)
            .HasForeignKey(p => p.RouteMatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(m => m.Headers)
            .WithOne(h => h.RouteMatch)
            .HasForeignKey(h => h.RouteMatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(m => m.Hosts)
            .WithOne(h => h.RouteMatch)
            .HasForeignKey(h => h.RouteMatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(m => m.Path)
            .HasMaxLength(RouteMatchConstants.PathMaxLength);
    }
}
