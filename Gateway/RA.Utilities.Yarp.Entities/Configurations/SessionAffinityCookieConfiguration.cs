using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class SessionAffinityCookieConfiguration : IEntityTypeConfiguration<SessionAffinityCookieEntity>
{
    public void Configure(EntityTypeBuilder<SessionAffinityCookieEntity> builder)
    {
        builder.ToTable("SessionAffinityCookies");
        builder.HasKey(c => c.Id);

        builder
            .Property(c => c.SecurePolicy)
            .HasConversion<string>()
            .HasMaxLength(SessionAffinityCookieConstants.SecurePolicyMaxLength);

        builder
            .Property(c => c.SameSite)
            .HasConversion<string>()
            .HasMaxLength(SessionAffinityCookieConstants.SameSiteMaxLength);

        builder
            .Property(c => c.Path)
            .HasMaxLength(SessionAffinityCookieConstants.PathMaxLength);

        builder
            .Property(c => c.Domain)
            .HasMaxLength(SessionAffinityCookieConstants.DomainMaxLength);
    }
}
