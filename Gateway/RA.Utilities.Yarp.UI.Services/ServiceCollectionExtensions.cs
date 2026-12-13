using System;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Api.Contracts.Extensions;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Abstractions.Definitions;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;
using RA.Utilities.Yarp.UI.Services.Abstractions.Topology;
using RA.Utilities.Yarp.UI.Services.Clusters;
using RA.Utilities.Yarp.UI.Services.Definitions;
using RA.Utilities.Yarp.UI.Services.Routes;
using RA.Utilities.Yarp.UI.Services.Topology;

namespace RA.Utilities.Yarp.UI.Services;

/// <summary>
/// Provides extension methods for registering YARP UI services.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds the YARP UI services to the service collection.
        /// </summary>
        /// <returns>The service collection.</returns>
        public IServiceCollection AddYarpUiServices()
        {
            services.AddContractsValidator();

            services
                .AddScoped<IClusterService, ClusterService>()
                .AddScoped<IClusterMetadataService, ClusterMetadataService>()
                .AddScoped<IDestinationMetadataService, DestinationMetadataService>()
                .AddScoped<IDestinationService, DestinationService>()
                .AddScoped<IHealthCheckService, HealthCheckService>()
                .AddScoped<IHttpClientConfigService, HttpClientConfigService>()
                .AddScoped<IHttpRequestConfigService, HttpRequestConfigService>()
                .AddScoped<ISessionAffinityService, SessionAffinityService>()
                .AddScoped<IConfigurationTransferService, ConfigurationTransferService>()
                .AddScoped<ITopologyService, TopologyService>()
                .AddScoped<IRouteMatchHeaderService, RouteMatchHeaderService>()
                .AddScoped<IRouteMatchQueryParameterService, RouteMatchQueryParameterService>()
                .AddScoped<IRouteMetadataService, RouteMetadataService>()
                .AddScoped<IRouteService, RouteService>()
                .AddScoped<IRouteTransformService, RouteTransformService>();

            return services;
        }
    }
}
