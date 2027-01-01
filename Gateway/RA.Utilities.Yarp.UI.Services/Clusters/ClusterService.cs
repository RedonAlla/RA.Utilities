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
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class ClusterService(IYarpDataStore store) : IClusterService
{
    public async Task<Result<string>> CreateAsync(ClusterContract request, CancellationToken cancellationToken)
    {
        string clusterId = request.ClusterId!;

        store.Clusters.Add(ClusterMappings.ToEntity(request));
        await store.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(clusterId);
    }

    public async Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken)
    {
        int deleted = await store.Clusters
            .Where(cluster => cluster.ClusterId == clusterId)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0
            ? Result.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."))
            : Result.Success();
    }

    public async Task<Result<ClusterContract>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .AsSplitQuery()
            .Include(c => c.Destinations)
            .ThenInclude(d => d.Metadata)
            .Include(c => c.SessionAffinity)
            .ThenInclude(a => a!.Cookie)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Passive)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Active)
            .Include(c => c.HttpClient)
            .ThenInclude(h => h!.WebProxy)
            .Include(c => c.HttpRequest)
            .Include(c => c.Metadata)
            .SingleOrDefaultAsync(c => c.ClusterId == clusterId, cancellationToken);

        return cluster is null
            ? Result<ClusterContract>.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."))
            : Result<ClusterContract>.Success(ClusterMappings.ToContract(cluster));
    }

    public async Task<Result<IReadOnlyList<ClusterContract>>> ListAsync(CancellationToken cancellationToken)
    {
        List<ClusterEntity> clusters = await store.Clusters
            .AsSplitQuery()
            .Include(c => c.Destinations)
            .ThenInclude(d => d.Metadata)
            .Include(c => c.SessionAffinity)
            .ThenInclude(a => a!.Cookie)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Passive)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Active)
            .Include(c => c.HttpClient)
            .ThenInclude(h => h!.WebProxy)
            .Include(c => c.HttpRequest)
            .Include(c => c.Metadata)
            .OrderBy(c => c.ClusterId)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ClusterContract>>.Success(
            [.. clusters.Select(ClusterMappings.ToContract)]);
    }

    private async Task<bool> ClusterExistsAsync(string clusterId, CancellationToken cancellationToken) =>
        await store.Clusters.AnyAsync(c => c.ClusterId == clusterId, cancellationToken);

    public async Task<Result> PatchAsync(string clusterId, ClusterPatchContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .SingleOrDefaultAsync(c => c.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        bool isRename = !string.Equals(request.ClusterId, clusterId, StringComparison.Ordinal);
        bool exists = await ClusterExistsAsync(request.ClusterId, cancellationToken);

        if (isRename && exists)
            return Result.Fail(Error.Conflict($"Cluster '{request.ClusterId}' already exists."));

        cluster.ClusterId = request.ClusterId;

        cluster.LoadBalancingPolicy = string.IsNullOrWhiteSpace(request.LoadBalancingPolicy)
            ? LoadBalancingPolicies.PowerOfTwoChoices
            : request.LoadBalancingPolicy;

        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReplaceAsync(string clusterId, ClusterContract request, CancellationToken cancellationToken)
    {
        bool isRename = !string.Equals(request.ClusterId, clusterId, StringComparison.Ordinal);
        bool exists = await ClusterExistsAsync(request.ClusterId!, cancellationToken);

        if (isRename && exists)
            return Result.Fail(Error.Conflict($"Cluster '{request.ClusterId}' already exists."));

        ClusterEntity? cluster = await store.Clusters
            .AsSplitQuery()
            .Include(c => c.Destinations)
            .ThenInclude(d => d.Metadata)
            .Include(c => c.SessionAffinity)
            .ThenInclude(a => a!.Cookie)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Passive)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Active)
            .Include(c => c.HttpClient)
            .ThenInclude(h => h!.WebProxy)
            .Include(c => c.HttpRequest)
            .Include(c => c.Metadata)
            .SingleOrDefaultAsync(c => c.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        store.Clusters.Update(ClusterMappings.ToEntity(request, cluster));
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
