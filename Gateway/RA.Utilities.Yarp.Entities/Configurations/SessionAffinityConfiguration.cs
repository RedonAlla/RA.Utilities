using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class SessionAffinityConfiguration : IEntityTypeConfiguration<SessionAffinityEntity>
{
    public void Configure(EntityTypeBuilder<SessionAffinityEntity> builder)
    {
        builder.ToTable("SessionAffinities");

        builder.HasKey(s => s.Id);

        builder
            .Property(s => s.AffinityKeyName)
            .HasMaxLength(SessionAffinityConstants.AffinityKeyNameMaxLength)
            .IsRequired();

        builder
            .HasOne(s => s.Cookie)
            .WithOne(c => c.SessionAffinity)
            .HasForeignKey<SessionAffinityCookieEntity>(c => c.SessionAffinityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(s => s.Policy)
            .HasMaxLength(SessionAffinityConstants.PolicyMaxLength);

        builder
            .Property(s => s.FailurePolicy)
            .HasMaxLength(SessionAffinityConstants.FailurePolicyMaxLength);
    }
}
