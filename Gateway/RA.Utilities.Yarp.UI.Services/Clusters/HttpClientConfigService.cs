using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Clusters;

internal sealed class HttpClientConfigService(IYarpDataStore store) : IHttpClientConfigService
{
    public async Task<Result<HttpClientBaseContract>> CreateAsync(string clusterId, HttpClientBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpClient)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<HttpClientBaseContract>.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        if (cluster.HttpClient is not null)
            return Result<HttpClientBaseContract>.Fail(
                Error.Conflict($"Cluster '{clusterId}' already has an HTTP client."));

        cluster.HttpClient = HttpClientMappings.ToEntity(request, cluster.Id);
        await store.SaveChangesAsync(cancellationToken);

        return Result<HttpClientBaseContract>.Success(request);
    }

    public async Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpClient)
            .ThenInclude(httpClient => httpClient!.WebProxy)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.HttpClient is null)
            return Result.Fail(Error.NotFound($"HTTP client configuration for cluster '{clusterId}' was not found."));

        await store.HttpClients
            .Where(httpClient => httpClient.ClusterId == cluster.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<HttpClientBaseContract>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
                .Include(cluster => cluster.HttpClient)
                .ThenInclude(httpClient => httpClient!.WebProxy)
                .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        return cluster?.HttpClient is null
            ? Result<HttpClientBaseContract>.Fail(Error.NotFound($"HTTP client configuration for cluster '{clusterId}' was not found."))
            : Result<HttpClientBaseContract>.Success(
                HttpClientMappings.ToContract(cluster.HttpClient));
    }

    public async Task<Result> ReplaceAsync(string clusterId, HttpClientBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HttpClient)
            .ThenInclude(httpClient => httpClient!.WebProxy)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.HttpClient is null)
            return Result.Fail(Error.NotFound($"HTTP client configuration for cluster '{clusterId}' was not found."));

        HttpClientMappings.ToEntity(request, cluster.HttpClient);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
