using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class WebProxyConfiguration : IEntityTypeConfiguration<WebProxyEntity>
{
    public void Configure(EntityTypeBuilder<WebProxyEntity> builder)
    {
        builder.ToTable("WebProxies");
        builder.HasKey(w => w.Id);

        builder
            .Property(w => w.Address)
            .HasMaxLength(WebProxyConstants.AddressMaxLength);
    }
}
