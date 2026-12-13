using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class DestinationMetadataService(IYarpDataStore store) : IDestinationMetadataService
{
    public async Task<Result> DeleteAsync(string clusterId, string destinationName, string key, CancellationToken cancellationToken)
    {
        DestinationEntity? destination = await store.Clusters
                .Where(cluster => cluster.ClusterId == clusterId)
                .SelectMany(cluster => cluster.Destinations)
                .Include(destination => destination.Metadata)
                .SingleOrDefaultAsync(destination => destination.Name == destinationName, cancellationToken);

        if (destination is null)
            return Result.Fail(Error.NotFound());

        DestinationMetadataEntity? entry = destination.Metadata.SingleOrDefault(entry => entry.Key == key);

        if (entry is null)
            return Result.Fail(Error.NotFound());

        destination.Metadata.Remove(entry);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string clusterId, string destinationName, string key, DestinationMetadataContract request, CancellationToken cancellationToken)
    {
        DestinationEntity? destination = await store.Clusters
                .Where(cluster => cluster.ClusterId == clusterId)
                .SelectMany(cluster => cluster.Destinations)
                .Include(destination => destination.Metadata)
                .SingleOrDefaultAsync(destination => destination.Name == destinationName, cancellationToken);

        if (destination is null)
            return Result.Fail(Error.NotFound());

        DestinationMetadataEntity? entry =
            destination.Metadata.SingleOrDefault(entry => entry.Key == key);

        if (entry is null)
            return Result.Fail(Error.NotFound());

        entry.Value = request.Value;
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
