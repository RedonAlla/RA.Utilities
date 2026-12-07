using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence;

internal sealed class DataStoreProxyConfig : IProxyConfig, IDisposable
{
    private CancellationTokenSource _cts = new();

    public DataStoreProxyConfig(IReadOnlyList<RouteConfig> routes, IReadOnlyList<ClusterConfig> clusters)
    {
        Routes = routes;
        Clusters = clusters;
        ChangeToken = new CancellationChangeToken(_cts.Token);
    }

    public IReadOnlyList<RouteConfig> Routes { get; }

    public IReadOnlyList<ClusterConfig> Clusters { get; }

    public IChangeToken ChangeToken { get; private set; }

    public void SignalChange()
    {
        CancellationTokenSource previousCts =
            Interlocked.Exchange(ref _cts, new CancellationTokenSource());

        ChangeToken = new CancellationChangeToken(_cts.Token);
        previousCts.Cancel();
        previousCts.Dispose();
    }

    public void Dispose() => _cts.Dispose();
}
