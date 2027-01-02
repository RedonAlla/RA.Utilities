using System;
using System.Linq;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using RA.Utilities.Yarp.UI.Services.Abstractions.Definitions;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;
using RA.Utilities.Yarp.UI.Services.Abstractions.Topology;

namespace RA.Utilities.Yarp.UI.Services.Tests.Extensions;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddYarpUiServices_RegistersScopedServices()
    {
        var services = new ServiceCollection();

        IServiceCollection returned = services.AddYarpUiServices();

        returned.Should().BeSameAs(services);

        Type[] serviceTypes =
        [
            typeof(IClusterService),
            typeof(IClusterMetadataService),
            typeof(IDestinationService),
            typeof(IDestinationMetadataService),
            typeof(IHealthCheckService),
            typeof(IHttpClientConfigService),
            typeof(IHttpRequestConfigService),
            typeof(ISessionAffinityService),
            typeof(IConfigurationTransferService),
            typeof(ITopologyService),
            typeof(IRouteService),
            typeof(IRouteMatchHeaderService),
            typeof(IRouteMatchQueryParameterService),
            typeof(IRouteMetadataService),
            typeof(IRouteTransformService),
        ];

        foreach (Type serviceType in serviceTypes)
        {
            ServiceDescriptor descriptor = services.Single(service => service.ServiceType == serviceType);

            descriptor.Lifetime.Should().Be(ServiceLifetime.Scoped);
        }
    }

    [Fact]
    public void AddYarpUiServices_RegistersContractValidators()
    {
        var services = new ServiceCollection();

        services.AddYarpUiServices();

        services.Should().Contain(service => service.ServiceType == typeof(IValidator<ClusterContract>));
        services.Should().Contain(service => service.ServiceType == typeof(IValidator<ClusterMetadataMergeContract>));
        services.Should().Contain(service => service.ServiceType == typeof(IValidator<RouteContract>));
        services.Should().Contain(service => service.ServiceType == typeof(IValidator<RouteMetadataMergeContract>));
    }
}
