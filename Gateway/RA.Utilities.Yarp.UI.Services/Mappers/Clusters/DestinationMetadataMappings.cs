using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class DestinationMetadataMappings
{
    public static List<DestinationMetadataEntity> ToEntities(Dictionary<string, string>? metadata) =>
        metadata is null
            ? []
            : [.. metadata.Select(pair => new DestinationMetadataEntity { Key = pair.Key, Value = pair.Value })];

    public static void Apply(Dictionary<string, string>? metadata, DestinationEntity destination)
    {
        var removed = new List<DestinationMetadataEntity>(destination.Metadata);

        foreach ((string? key, string? value) in metadata ?? [])
        {
            DestinationMetadataEntity? entry =
                destination.Metadata.Find(existing => string.Equals(existing.Key, key, StringComparison.Ordinal));

            if (entry is null)
            {
                destination.Metadata.Add(new DestinationMetadataEntity { Key = key, Value = value });
                continue;
            }

            entry.Value = value;
            removed.Remove(entry);
        }

        foreach (DestinationMetadataEntity? orphan in removed)
            destination.Metadata.Remove(orphan);
    }

    public static Dictionary<string, string>? ToContract(DestinationEntity destination) =>
        destination.Metadata.Count == 0
            ? null
            : destination.Metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);
}
