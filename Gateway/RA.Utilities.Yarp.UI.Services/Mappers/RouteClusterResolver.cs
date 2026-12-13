using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers;

internal static class RouteClusterResolver
{
    public static Task<Guid?> ResolveAsync(
        IYarpDataStore dataStore,
        string? clusterId,
        CancellationToken cancellationToken
    ) =>
        string.IsNullOrWhiteSpace(clusterId)
            ? Task.FromResult<Guid?>(null)
            : dataStore.Clusters
                .Where(cluster => cluster.ClusterId == clusterId)
                .Select(cluster => (Guid?)cluster.Id)
                .SingleOrDefaultAsync(cancellationToken);
}