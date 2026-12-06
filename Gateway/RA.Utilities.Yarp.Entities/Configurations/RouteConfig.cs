using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteConfig : IEntityTypeConfiguration<RouteEntity>
{
    public void Configure(EntityTypeBuilder<RouteEntity> builder)
    {
        builder.ToTable("Routes");
        builder.HasKey(r => r.Id);

        builder
            .Property(r => r.RouteId)
            .HasMaxLength(RouteConstants.RouteIdMaxLength)
            .IsRequired();

        builder
        .HasIndex(r => r.RouteId)
        .IsUnique();

        builder
            .HasOne(r => r.Match)
            .WithOne(m => m.Route)
            .HasForeignKey<RouteMatchEntity>(m => m.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(r => r.Metadata)
            .WithOne(m => m.Route)
            .HasForeignKey(m => m.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(r => r.Transforms)
            .WithOne(t => t.Route)
            .HasForeignKey(t => t.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(r => r.Cluster)
            .WithMany(c => c.Routes)
            .HasForeignKey(r => r.ClusterId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .Property(r => r.AuthorizationPolicy)
            .HasMaxLength(RouteConstants.AuthorizationPolicyMaxLength);

        builder
            .Property(r => r.RateLimiterPolicy)
            .HasMaxLength(RouteConstants.RateLimiterPolicyMaxLength);

        builder
            .Property(r => r.OutputCachePolicy)
            .HasMaxLength(RouteConstants.OutputCachePolicyMaxLength);

        builder
            .Property(r => r.TimeoutPolicy)
            .HasMaxLength(RouteConstants.TimeoutPolicyMaxLength);

        builder
            .Property(r => r.CorsPolicy)
            .HasMaxLength(RouteConstants.CorsPolicyMaxLength);
    }
}
