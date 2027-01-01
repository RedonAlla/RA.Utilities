using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class HttpRequestConfigService(IYarpDataStore store) : IHttpRequestConfigService
{
    public async Task<Result<ForwarderRequestBaseContract>> CreateAsync(string clusterId, ForwarderRequestBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpRequest)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<ForwarderRequestBaseContract>.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        if (cluster.HttpRequest is not null)
            return Result<ForwarderRequestBaseContract>.Fail(
                Error.Conflict($"Cluster '{clusterId}' already has an HTTP request."));

        cluster.HttpRequest = HttpRequestMappings.ToEntity(request, cluster.Id);
        await store.SaveChangesAsync(cancellationToken);

        return Result<ForwarderRequestBaseContract>.Success(request);
    }

    public async Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpRequest)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.HttpRequest is null)
            return Result.Fail(Error.NotFound($"HTTP request configuration for cluster '{clusterId}' was not found."));

        store.ForwarderRequests.Remove(cluster.HttpRequest);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<ForwarderRequestBaseContract>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpRequest)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        return cluster?.HttpRequest is null
            ? Result<ForwarderRequestBaseContract>.Fail(Error.NotFound($"HTTP request configuration for cluster '{clusterId}' was not found."))
            : Result<ForwarderRequestBaseContract>.Success(
                HttpRequestMappings.ToContract(cluster.HttpRequest));
    }

    public async Task<Result> ReplaceAsync(string clusterId, ForwarderRequestBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpRequest)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.HttpRequest is null)
            return Result.Fail(Error.NotFound($"HTTP request configuration for cluster '{clusterId}' was not found."));

        HttpRequestMappings.ToEntity(request, cluster.HttpRequest);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
