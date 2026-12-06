using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class ClusterConfiguration : IEntityTypeConfiguration<ClusterEntity>
{
    public void Configure(EntityTypeBuilder<ClusterEntity> builder)
    {
        builder.ToTable("Clusters");
        builder.HasKey(c => c.Id);

        builder
            .Property(c => c.ClusterId)
            .HasMaxLength(ClusterConstants.ClusterIdMaxLength)
            .IsRequired();

        builder
            .HasIndex(c => c.ClusterId).IsUnique();

        builder
            .HasMany(c => c.Destinations)
            .WithOne(d => d.Cluster)
            .HasForeignKey(d => d.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Metadata)
            .WithOne(m => m.Cluster)
            .HasForeignKey(m => m.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.SessionAffinity)
            .WithOne(s => s.Cluster)
            .HasForeignKey<SessionAffinityEntity>(s => s.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.HealthCheck)
            .WithOne(h => h.Cluster)
            .HasForeignKey<HealthCheckEntity>(h => h.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.HttpClient)
            .WithOne(h => h.Cluster)
            .HasForeignKey<HttpClientEntity>(h => h.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.HttpRequest)
            .WithOne(h => h.Cluster)
            .HasForeignKey<ForwarderRequestEntity>(h => h.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(c => c.LoadBalancingPolicy)
            .HasMaxLength(ClusterConstants.LoadBalancingPolicyMaxLength);
    }
}
