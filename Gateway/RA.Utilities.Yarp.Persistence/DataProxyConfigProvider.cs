using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Persistence.Mapper;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence;

internal sealed class DataStoreProxyConfigProvider : IProxyConfigProvider
{
    private readonly IServiceScopeFactory _scopeFactory;

    private volatile DataStoreProxyConfig _config;

    public DataStoreProxyConfigProvider(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        _config = LoadConfig();
    }

    public IProxyConfig GetConfig() => _config;

    private DataStoreProxyConfig LoadConfig()
    {
        using IServiceScope scope = _scopeFactory.CreateScope();
        IYarpDataStore dataStore = scope.ServiceProvider.GetRequiredService<IYarpDataStore>();

        IReadOnlyList<RouteConfig> routes = LoadRoutes(dataStore);
        IReadOnlyList<ClusterConfig> clusters = LoadClusters(dataStore);
        return new DataStoreProxyConfig(routes, clusters);
    }

    private static IReadOnlyList<RouteConfig> LoadRoutes(IYarpDataStore dataStore)
    {
        return [.. dataStore.Routes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(r => r.Match)
            .ThenInclude(m => m.QueryParameters)
            .Include(r => r.Match)
            .ThenInclude(m => m.Headers)
            .Include(r => r.Match)
            .ThenInclude(m => m.Hosts)
            .Include(r => r.Metadata)
            .Include(r => r.Transforms)
            .Include(r => r.Cluster)
            .AsEnumerable()
            .Select(RouteMapper.ToRouteConfig)
        ];
    }

    private static IReadOnlyList<ClusterConfig> LoadClusters(IYarpDataStore dataStore)
    {
        return [.. dataStore.Clusters
            .AsNoTracking()
            .AsSplitQuery()
            .Include(c => c.Destinations)
            .ThenInclude(d => d.Metadata)
            .Include(c => c.SessionAffinity)
            .ThenInclude(s => s!.Cookie)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Passive)
            .Include(c => c.HealthCheck)
            .ThenInclude(h => h!.Active)
            .Include(c => c.HttpClient)
            .ThenInclude(h => h!.WebProxy)
            .Include(c => c.HttpRequest)
            .Include(c => c.Metadata)
            .Select(ClusterMapper.ToClusterConfig)
        ];
    }

    public void Reload()
    {
        DataStoreProxyConfig previousConfig = _config;
        _config = LoadConfig();
        previousConfig.SignalChange();
    }
}