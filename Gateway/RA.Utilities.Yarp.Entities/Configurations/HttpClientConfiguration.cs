using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class HttpClientConfiguration : IEntityTypeConfiguration<HttpClientEntity>
{
    public void Configure(EntityTypeBuilder<HttpClientEntity> builder)
    {
        builder.ToTable("HttpClients");
        builder.HasKey(h => h.Id);

        builder
            .Property(h => h.ClusterId)
            .IsRequired();

        builder
            .HasOne(h => h.WebProxy)
            .WithOne(w => w.HttpClient)
            .HasForeignKey<WebProxyEntity>(w => w.HttpClientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Property(h => h.RequestHeaderEncoding)
            .HasMaxLength(HttpClientConstants.RequestHeaderEncodingMaxLength);

        builder
            .Property(h => h.ResponseHeaderEncoding)
            .HasMaxLength(HttpClientConstants.ResponseHeaderEncodingMaxLength);
    }
}
