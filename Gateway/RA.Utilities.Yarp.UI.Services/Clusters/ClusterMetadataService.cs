using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class ClusterMetadataService(IYarpDataStore store) : IClusterMetadataService
{
    public async Task<Result> DeleteAllAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(c => c.Metadata)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound());

        int deleted = await store.ClusterMetadata
            .Where(m => m.ClusterId == cluster.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? Result.Fail(Error.NotFound()) : Result.Success();
    }

    public async Task<Result> DeleteAsync(string clusterId, string key, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
                .Include(cluster => cluster.Metadata)
                .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound());

        int deleted = await store.ClusterMetadata
            .Where(m => m.ClusterId == cluster.Id && m.Key == key)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? Result.Fail(Error.NotFound()) : Result.Success();
    }

    public async Task<Result<Dictionary<string, string>>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(c => c.Metadata)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null || cluster.Metadata.Count == 0)
            return Result<Dictionary<string, string>>.Fail(Error.NotFound());

        return Result<Dictionary<string, string>>.Success(MetadataMappings.ToContract(cluster.Metadata));
    }

    public async Task<Result<Dictionary<string, string>>> MergeAsync(string clusterId, Dictionary<string, string> metadata, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
                .Include(c => c.Metadata)
                .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<Dictionary<string, string>>.Fail(Error.NotFound());

        MetadataMappings.Merge(cluster, metadata);
        await store.SaveChangesAsync(cancellationToken);

        return Result<Dictionary<string, string>>.Success(MetadataMappings.ToContract(cluster.Metadata));
    }

    public async Task<Result> ReplaceAsync(string clusterId, Dictionary<string, string> metadata, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(c => c.Metadata)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null || cluster.Metadata.Count == 0)
            return Result.Fail(Error.NotFound());

        MetadataMappings.ToEntity(metadata, cluster);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string clusterId, string key, ClusterMetadataContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.Metadata)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound());

        ClusterMetadataEntity? entry = cluster.Metadata.SingleOrDefault(entry => entry.Key == key);

        if (entry is null)
            return Result.Fail(Error.NotFound());

        entry.Value = request.Value;
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
