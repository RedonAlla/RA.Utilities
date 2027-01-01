using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class DestinationService(IYarpDataStore store) : IDestinationService
{
    public async Task<Result<string>> CreateAsync(string clusterId, DestinationBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.Destinations)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<string>.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        bool exists = cluster.Destinations.Any(destination => destination.Name == request.Name);

        if (exists)
            return Result<string>.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(DestinationBaseContract.Name)] = ["Name must be unique (case-sensitive)."],
            }));

        cluster.Destinations.Add(DestinationMappings.ToEntity(request, cluster.Id));
        await store.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(request.Name);
    }

    public async Task<Result> DeleteAsync(string clusterId, string destinationName, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        int deleted = await store.Destinations
            .Where(d => d.ClusterId == cluster.Id && d.Name == destinationName)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0
            ? Result.Fail(Error.NotFound($"Destination '{destinationName}' was not found for cluster '{clusterId}'."))
            : Result.Success();
    }

    public async Task<Result<DestinationBaseContract>> GetAsync(string clusterId, string destinationName, CancellationToken cancellationToken)
    {
        DestinationEntity? destination = await store.Clusters
            .Where(cluster => cluster.ClusterId == clusterId)
            .SelectMany(cluster => cluster.Destinations)
            .Include(destination => destination.Metadata)
            .FirstOrDefaultAsync(destination => destination.Name == destinationName, cancellationToken);

        return destination is null
            ? Result<DestinationBaseContract>.Fail(Error.NotFound($"Destination '{destinationName}' was not found for cluster '{clusterId}'."))
            : Result<DestinationBaseContract>.Success(DestinationMappings.ToContract(destination));
    }

    public async Task<Result> ReplaceAsync(string clusterId, string destinationName, DestinationBaseContract request, CancellationToken cancellationToken)
    {
        if (request.Name != destinationName)
            return Result.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(DestinationBaseContract.Name)] = [$"Name in the body must match '{destinationName}'."],
            }));

        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.Destinations)
            .ThenInclude(destination => destination.Metadata)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        DestinationEntity? destination =
            cluster.Destinations.FirstOrDefault(destination => destination.Name == destinationName);

        if (destination is null)
            return Result.Fail(Error.NotFound($"Destination '{destinationName}' was not found for cluster '{clusterId}'."));

        bool exists =
            cluster.Destinations.Any(other => other.Id != destination.Id && other.Name == request.Name);

        if (exists)
            return Result.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(DestinationBaseContract.Name)] = ["Name must be unique (case-sensitive)."],
            }));

        DestinationMappings.ToEntity(request, destination);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
