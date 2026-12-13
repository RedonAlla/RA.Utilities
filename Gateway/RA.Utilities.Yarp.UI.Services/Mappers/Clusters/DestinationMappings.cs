using System;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class DestinationMappings
{
    public static DestinationEntity ToEntity(DestinationBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        Name = request.Name,
        Address = request.Address,
        Health = request.Health,
        Metadata = DestinationMetadataMappings.ToEntities(request.Metadata),
        Host = request.Host,
    };

    public static DestinationEntity ToEntity(DestinationBaseContract request, DestinationEntity destination)
    {
        destination.Address = request.Address;
        destination.Health = request.Health;
        DestinationMetadataMappings.Apply(request.Metadata, destination);
        destination.Host = request.Host;

        return destination;
    }

    public static DestinationBaseContract ToContract(DestinationEntity destination) => new()
    {
        Name = destination.Name,
        Address = destination.Address,
        Health = destination.Health,
        Metadata = DestinationMetadataMappings.ToContract(destination),
        Host = destination.Host,
    };
}
