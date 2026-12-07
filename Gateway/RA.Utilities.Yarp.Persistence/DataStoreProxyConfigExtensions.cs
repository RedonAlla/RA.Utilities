using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence;

/// <summary>
/// Provides extensions for configuring a data store as the YARP proxy configuration source.
/// </summary>
public static class DataStoreProxyConfigExtensions
{
    extension(IReverseProxyBuilder builder)
    {
        /// <summary>
        /// Loads proxy configuration from the data store.
        /// </summary>
        public IReverseProxyBuilder LoadFromDataBase()
        {
            builder.Services.AddSingleton<IProxyConfigProvider, DataStoreProxyConfigProvider>();
            builder.Services.AddSingleton<IProxyConfig, DataStoreProxyConfig>();
            return builder;
        }
    }
}
