using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Topology;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Topology;

namespace RA.Utilities.Yarp.UI.Services.Topology;

internal sealed class TopologyService(IYarpDataStore store) : ITopologyService
{
    public async Task<Result<TopologyContract>> GetAsync(CancellationToken cancellationToken)
    {
        TopologyRouteContract[] routes = await store.Routes
            .AsNoTracking()
            .OrderBy(route => route.RouteId)
            .Select(route => new TopologyRouteContract
            {
                RouteId = route.RouteId,
                ClusterId = route.Cluster!.ClusterId,
            })
            .ToArrayAsync(cancellationToken);

        TopologyClusterContract[] clusters = await store.Clusters
            .AsNoTracking()
            .OrderBy(cluster => cluster.ClusterId)
            .Select(cluster => new TopologyClusterContract
            {
                ClusterId = cluster.ClusterId,
                Destinations = cluster.Destinations
                    .OrderBy(destination => destination.Name)
                    .Select(destination => new TopologyDestinationContract
                    {
                        Name = destination.Name,
                        Address = destination.Address,
                    })
                    .ToArray(),
            })
            .ToArrayAsync(cancellationToken);

        return Result<TopologyContract>.Success(new TopologyContract
        {
            Routes = routes,
            Clusters = clusters,
        });
    }
}
