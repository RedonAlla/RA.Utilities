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

internal sealed class HealthCheckService(IYarpDataStore store) : IHealthCheckService
{
    public async Task<Result<HealthCheckBaseContract>> CreateAsync(string clusterId, HealthCheckBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HealthCheck)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<HealthCheckBaseContract>.Fail(Error.NotFound());

        if (cluster.HealthCheck is not null)
            return Result<HealthCheckBaseContract>.Fail(
                Error.Conflict($"Cluster '{clusterId}' already has a health check."));

        cluster.HealthCheck = HealthCheckMappings.ToEntity(request, cluster.Id);
        await store.SaveChangesAsync(cancellationToken);

        return Result<HealthCheckBaseContract>.Success(request);
    }

    public async Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result.Fail(Error.NotFound());

        int deleted = await store.HealthChecks
            .Where(h => h.ClusterId == cluster.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0
            ? Result.Fail(Error.NotFound())
            : Result.Success();
    }

    public async Task<Result<HealthCheckBaseContract>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HealthCheck)
                .ThenInclude(healthCheck => healthCheck!.Active)
            .Include(cluster => cluster.HealthCheck)
                .ThenInclude(healthCheck => healthCheck!.Passive)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        return cluster?.HealthCheck is null
            ? Result<HealthCheckBaseContract>.Fail(Error.NotFound())
            : Result<HealthCheckBaseContract>.Success(HealthCheckMappings.ToContract(cluster.HealthCheck));
    }

    public async Task<Result> ReplaceAsync(string clusterId, HealthCheckBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.HealthCheck)
                .ThenInclude(healthCheck => healthCheck!.Active)
            .Include(cluster => cluster.HealthCheck)
                .ThenInclude(healthCheck => healthCheck!.Passive)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.HealthCheck is null)
            return Result.Fail(Error.NotFound());

        HealthCheckMappings.ToEntity(request, cluster.HealthCheck);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
