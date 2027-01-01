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

internal sealed class SessionAffinityService(IYarpDataStore store) : ISessionAffinityService
{
    public async Task<Result<SessionAffinityBaseContract>> CreateAsync(string clusterId, SessionAffinityBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.SessionAffinity)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster is null)
            return Result<SessionAffinityBaseContract>.Fail(Error.NotFound($"Cluster '{clusterId}' was not found."));

        if (cluster.SessionAffinity is not null)
            return Result<SessionAffinityBaseContract>.Fail(
                Error.Conflict($"Cluster '{clusterId}' already has session affinity."));

        cluster.SessionAffinity = SessionAffinityMappings.ToEntity(request, cluster.Id);
        await store.SaveChangesAsync(cancellationToken);

        return Result<SessionAffinityBaseContract>.Success(request);
    }

    public async Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
                .Include(cluster => cluster.SessionAffinity)
                .ThenInclude(affinity => affinity!.Cookie)
                .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.SessionAffinity is null)
            return Result.Fail(Error.NotFound($"Session affinity for cluster '{clusterId}' was not found."));

        await store.SessionAffinity
            .Where(s => s.ClusterId == cluster.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<SessionAffinityBaseContract>> GetAsync(string clusterId, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.SessionAffinity)
            .ThenInclude(affinity => affinity!.Cookie)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        return cluster?.SessionAffinity is null
            ? Result<SessionAffinityBaseContract>.Fail(Error.NotFound($"Session affinity for cluster '{clusterId}' was not found."))
            : Result<SessionAffinityBaseContract>.Success(
                SessionAffinityMappings.ToContract(cluster.SessionAffinity));
    }

    public async Task<Result> ReplaceAsync(string clusterId, SessionAffinityBaseContract request, CancellationToken cancellationToken)
    {
        ClusterEntity? cluster = await store.Clusters
            .Include(cluster => cluster.SessionAffinity)
            .ThenInclude(affinity => affinity!.Cookie)
            .SingleOrDefaultAsync(cluster => cluster.ClusterId == clusterId, cancellationToken);

        if (cluster?.SessionAffinity is null)
            return Result.Fail(Error.NotFound($"Session affinity for cluster '{clusterId}' was not found."));

        SessionAffinityMappings.ToEntity(request, cluster.SessionAffinity);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
