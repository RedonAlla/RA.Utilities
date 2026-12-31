using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Definitions;
using RA.Utilities.Yarp.UI.Services.Mappers;
using RA.Utilities.Yarp.UI.Services.Mappers.Clusters;
using RA.Utilities.Yarp.UI.Services.Mappers.Definitions;
using RA.Utilities.Yarp.UI.Services.Mappers.Routes;

namespace RA.Utilities.Yarp.UI.Services.Definitions;

internal sealed class ConfigurationTransferService(
    IYarpDataStore store,
    IValidator<ClusterContract> clusterValidator,
    IValidator<RouteContract> routeValidator,
    IOptions<JsonOptions> jsonOptions) : IConfigurationTransferService
{
    private readonly JsonOptions _jsonOptions = jsonOptions.Value;

    public async Task<Result<byte[]>> ExportAsync(CancellationToken cancellationToken)
    {
        List<ClusterEntity> clusters = await store.Clusters
            .AsNoTracking()
            .AsSplitQuery()
            .Include(cluster => cluster.Destinations)
            .ThenInclude(destination => destination.Metadata)
            .Include(cluster => cluster.SessionAffinity)
            .ThenInclude(affinity => affinity!.Cookie)
            .Include(cluster => cluster.HealthCheck)
            .ThenInclude(healthCheck => healthCheck!.Passive)
            .Include(cluster => cluster.HealthCheck)
            .ThenInclude(healthCheck => healthCheck!.Active)
            .Include(cluster => cluster.HttpClient)
            .ThenInclude(httpClient => httpClient!.WebProxy)
            .Include(cluster => cluster.HttpRequest)
            .Include(cluster => cluster.Metadata)
            .OrderBy(cluster => cluster.ClusterId)
            .ToListAsync(cancellationToken);

        List<RouteEntity> routes = await store.Routes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(route => route.Match)
            .ThenInclude(match => match.QueryParameters)
            .Include(route => route.Match)
            .ThenInclude(match => match.Headers)
            .Include(route => route.Match)
            .ThenInclude(match => match.Hosts)
            .Include(route => route.Metadata)
            .Include(route => route.Transforms)
            .OrderBy(route => route.RouteId)
            .ToListAsync(cancellationToken);

        var clusterNames = clusters.ToDictionary(cluster => cluster.Id, cluster => cluster.ClusterId);

        var file = new ProxyConfigFileContract
        {
            ReverseProxy = new ReverseProxySectionContract
            {
                Routes = routes.ToDictionary(
                    route => route.RouteId,
                    route => ExportMappings.ToRouteImport(RouteMappings.ToContract(
                        route,
                        route.ClusterId is { } clusterEntityId ? clusterNames[clusterEntityId] : null)),
                    StringComparer.Ordinal),
                Clusters = clusters.ToDictionary(
                    cluster => cluster.ClusterId,
                    cluster => ExportMappings.ToClusterImport(ClusterMappings.ToContract(cluster)),
                    StringComparer.Ordinal),
            },
        };

        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(file, jsonOptions.Value.SerializerOptions);
        return Result<byte[]>.Success(bytes);
    }

    public async Task<Result<ImportResultContract>> ImportAsync(Stream stream, CancellationToken cancellationToken)
    {
        if (stream.CanSeek && stream.Length == 0)
            return Result<ImportResultContract>.Fail(Error.Validation(
                new Dictionary<string, string[]>
                {
                    ["file"] = ["A non-empty JSON configuration file is required."],
                }));

        ProxyConfigFileContract? config;

        try
        {
            config = await JsonSerializer.DeserializeAsync<ProxyConfigFileContract>(
                stream, _jsonOptions.SerializerOptions, cancellationToken);
        }
        catch (JsonException exception)
        {
            return Result<ImportResultContract>.Fail(
                Error.Invalid($"The file is not a valid JSON configuration: {exception.Message}"));
        }

        if (config?.ReverseProxy is null)
            return Result<ImportResultContract>.Fail(Error.Validation(
                new Dictionary<string, string[]>
                {
                    ["ReverseProxy"] = ["The file must contain a 'ReverseProxy' section."],
                }));

        Dictionary<string, ClusterImportContract> clusterImports = config.ReverseProxy.Clusters ?? [];
        Dictionary<string, RouteImportContract> routeImports = config.ReverseProxy.Routes ?? [];

        if (clusterImports.Count == 0 && routeImports.Count == 0)
            return Result<ImportResultContract>.Fail(Error.Validation(
                new Dictionary<string, string[]>
                {
                    ["ReverseProxy"] = ["The configuration must define at least one route or cluster."],
                }));

        var errors = new Dictionary<string, string[]>();
        AddNullDefinitionErrors(errors, clusterImports, routeImports);

        ClusterContract[] clusters = [.. clusterImports
            .Where(pair => pair.Value is not null)
            .Select(pair => ImportMappings.ToClusterContract(pair.Key, pair.Value))
        ];

        RouteContract[] routes = [.. routeImports
            .Where(pair => pair.Value is not null)
            .Select(pair => ImportMappings.ToRouteContract(pair.Key, pair.Value))
        ];

        foreach (ClusterContract cluster in clusters)
        {
            ValidationResult result = await clusterValidator.ValidateAsync(cluster, cancellationToken);
            AddErrors(errors, $"Clusters['{cluster.ClusterId}']", result);
        }

        foreach (RouteContract route in routes)
        {
            ValidationResult result = await routeValidator.ValidateAsync(route, cancellationToken);
            AddErrors(errors, $"Routes['{route.RouteId}']", result);
        }

        if (errors.Count > 0)
            return Result<ImportResultContract>.Fail(Error.Validation(errors));

        string[] clusterIds = [.. clusters.Select(cluster => cluster.ClusterId!)];
        string[] routeIds = [.. routes.Select(route => route.RouteId!)];

        List<string> existingClusters = await store.Clusters
            .Where(cluster => clusterIds.Contains(cluster.ClusterId))
            .Select(cluster => cluster.ClusterId)
            .ToListAsync(cancellationToken);

        List<string> existingRoutes = await store.Routes
            .Where(route => routeIds.Contains(route.RouteId))
            .Select(route => route.RouteId)
            .ToListAsync(cancellationToken);

        if (existingClusters.Count > 0 || existingRoutes.Count > 0)
        {
            var conflicts = new List<string>();

            if (existingClusters.Count > 0)
                conflicts.Add($"clusters: {string.Join(", ", existingClusters)}");

            if (existingRoutes.Count > 0)
                conflicts.Add($"routes: {string.Join(", ", existingRoutes)}");

            return Result<ImportResultContract>.Fail(Error.Conflict(
                $"The configuration conflicts with existing definitions ({string.Join("; ", conflicts)}). Nothing was imported."));
        }

        ClusterEntity[] clusterEntities = [.. clusters.Select(ClusterMappings.ToEntity)];

        Dictionary<string, Guid> importedClusterIds =
            clusterEntities.ToDictionary(cluster => cluster.ClusterId, cluster => cluster.Id);

        var routeClusterEntityIds = new Guid?[routes.Length];

        for (int index = 0; index < routes.Length; index++)
        {
            RouteContract route = routes[index];

            if (string.IsNullOrWhiteSpace(route.ClusterId))
                continue;

            if (importedClusterIds.TryGetValue(route.ClusterId, out Guid importedId))
            {
                routeClusterEntityIds[index] = importedId;
                continue;
            }

            Guid? clusterEntityId = await RouteClusterResolver.ResolveAsync(store, route.ClusterId, cancellationToken);

            if (clusterEntityId is null)
            {
                errors[$"Routes['{route.RouteId}'].ClusterId"] =
                    [$"Cluster '{route.ClusterId}' does not exist."];

                continue;
            }

            routeClusterEntityIds[index] = clusterEntityId;
        }

        if (errors.Count > 0)
            return Result<ImportResultContract>.Fail(Error.Validation(errors));

        store.Clusters.AddRange(clusterEntities);

        for (int index = 0; index < routes.Length; index++)
            store.Routes.Add(RouteMappings.ToEntity(routes[index], routes[index].RouteId!, routeClusterEntityIds[index]));

        await store.SaveChangesAsync(cancellationToken);

        return Result<ImportResultContract>.Success(new ImportResultContract
        {
            Clusters = clusterIds,
            Routes = routeIds,
        });
    }

    private static void AddErrors(Dictionary<string, string[]> errors, string prefix, ValidationResult result)
    {
        foreach (KeyValuePair<string, string[]> entry in result.ToDictionary())
            errors[$"{prefix}.{entry.Key}"] = entry.Value;
    }

    private static void AddNullDefinitionErrors(
        Dictionary<string, string[]> errors,
        Dictionary<string, ClusterImportContract> clusterImports,
        Dictionary<string, RouteImportContract> routeImports)
    {
        foreach (KeyValuePair<string, ClusterImportContract> entry in clusterImports)
        {
            if (entry.Value is null)
            {
                errors[$"Clusters['{entry.Key}']"] = ["The cluster definition must not be null."];
                continue;
            }

            if (entry.Value.Destinations is null)
                continue;

            foreach (KeyValuePair<string, DestinationImportContract> destination in entry.Value.Destinations)
            {
                if (destination.Value is null)
                    errors[$"Clusters['{entry.Key}'].Destinations['{destination.Key}']"] = ["The destination definition must not be null."];
            }
        }

        foreach (KeyValuePair<string, RouteImportContract> entry in routeImports)
        {
            if (entry.Value is null)
                errors[$"Routes['{entry.Key}']"] = ["The route definition must not be null."];
        }
    }
}
