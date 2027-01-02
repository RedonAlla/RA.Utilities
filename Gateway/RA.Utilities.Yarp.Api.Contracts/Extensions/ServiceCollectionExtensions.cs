using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Extensions;

/// <summary>
/// Provides extension methods for registering contract validators with an <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the contract validators with the dependency injection container.
        /// </summary>
        /// <returns>The service collection with the contract validators registered.</returns>
        public IServiceCollection AddContractsValidator()
        {
            services.AddScoped<IValidator<ClusterContract>, ClusterContractValidator>();
            services.AddScoped<IValidator<ClusterPatchContract>, ClusterPatchContractValidator>();
            services.AddScoped<IValidator<ClusterMetadataEntryContract>, ClusterMetadataEntryContractValidator>();
            services.AddScoped<IValidator<ClusterMetadataMergeContract>, ClusterMetadataMergeContractValidator>();
            services.AddScoped<IValidator<RouteContract>, RouteContractValidator>();
            services.AddScoped<IValidator<RouteMetadataEntryContract>, RouteMetadataEntryContractValidator>();
            services.AddScoped<IValidator<RouteMetadataMergeContract>, RouteMetadataMergeContractValidator>();
            services.AddScoped<IValidator<RouteTransformContract>, RouteTransformContractValidator>();
            services.AddScoped<IValidator<RouteTransformUpdateContract>, RouteTransformUpdateContractValidator>();
            services.AddScoped<IValidator<RouteTransformContract[]>, RouteTransformsUpdateValidator>();
            services.AddScoped<IValidator<RouteHeaderBaseContract>, RouteHeaderValidator>();
            services.AddScoped<IValidator<RouteHeaderUpdateContract>, RouteHeaderUpdateContractValidator>();
            services.AddScoped<IValidator<RouteHeaderBaseContract[]>, RouteHeadersUpdateValidator>();
            services.AddScoped<IValidator<RouteQueryParameterBaseContract>, RouteQueryParameterContractValidator>();
            services.AddScoped<IValidator<RouteQueryParameterUpdateContract>, RouteQueryParameterUpdateContractValidator>();
            services.AddScoped<IValidator<RouteQueryParameterBaseContract[]>, RouteQueryParametersUpdateValidator>();
            services.AddScoped<IValidator<DestinationBaseContract>, DestinationContractValidator>();
            services.AddScoped<IValidator<SessionAffinityBaseContract>, SessionAffinityContractValidator>();
            services.AddScoped<IValidator<HealthCheckBaseContract>, HealthCheckContractValidator>();
            services.AddScoped<IValidator<HttpClientBaseContract>, HttpClientContractValidator>();
            services.AddScoped<IValidator<ForwarderRequestBaseContract>, ForwarderContractValidator<ForwarderRequestBaseContract>>();

            return services;
        }
    }
}
