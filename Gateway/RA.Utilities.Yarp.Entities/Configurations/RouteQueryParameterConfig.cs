using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RA.Utilities.Yarp.Entities.Constants;

namespace RA.Utilities.Yarp.Entities.Configurations;

internal sealed class RouteQueryParameterConfig : IEntityTypeConfiguration<RouteQueryParameterEntity>
{
    public void Configure(EntityTypeBuilder<RouteQueryParameterEntity> builder)
    {
        builder.ToTable("RouteQueryParameters");
        builder.HasKey(p => p.Id);

        builder
            .Property(p => p.Name)
            .HasMaxLength(RouteQueryParameterConstants.NameMaxLength)
            .IsRequired();

        builder
            .HasIndex(p => new { p.RouteMatchId, p.Name })
            .IsUnique();
    }
}
