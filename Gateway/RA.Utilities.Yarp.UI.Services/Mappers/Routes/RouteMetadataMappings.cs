using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Routes;

internal static class RouteMetadataMappings
{
    public static Dictionary<string, string> ToContract(IEnumerable<RouteMetadataEntity> metadata) =>
        metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);

    public static RouteEntity Merge(RouteEntity route, Dictionary<string, string> metadata)
    {
        foreach ((string? key, string? value) in metadata)
        {
            RouteMetadataEntity? entry = route.Metadata.Find(existing => existing.Key == key);

            if (entry is null)
                route.Metadata.Add(new RouteMetadataEntity { RouteId = route.Id, Key = key, Value = value });
            else
                entry.Value = value;
        }

        return route;
    }

    public static RouteEntity ToEntity(Dictionary<string, string> metadata, RouteEntity route)
    {
        var removed = new List<RouteMetadataEntity>(route.Metadata);

        foreach ((string? key, string? value) in metadata)
        {
            RouteMetadataEntity? entry =
                route.Metadata.Find(existing => string.Equals(existing.Key, key, System.StringComparison.Ordinal));

            if (entry is null)
            {
                route.Metadata.Add(new RouteMetadataEntity
                {
                    RouteId = route.Id,
                    Key = key,
                    Value = value,
                });

                continue;
            }

            entry.Value = value;
            removed.Remove(entry);
        }

        foreach (RouteMetadataEntity orphan in removed)
            route.Metadata.Remove(orphan);

        return route;
    }
}