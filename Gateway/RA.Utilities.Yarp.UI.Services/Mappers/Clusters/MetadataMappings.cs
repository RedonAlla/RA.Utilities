using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class MetadataMappings
{
    public static Dictionary<string, string> ToContract(IEnumerable<ClusterMetadataEntity> metadata) =>
        metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);

    public static ClusterEntity Merge(ClusterEntity cluster, ClusterMetadataMergeContract metadata)
    {
        foreach (ClusterMetadataEntryContract requestEntry in metadata.Entries)
        {
            ClusterMetadataEntity? entry = cluster.Metadata.Find(existing => existing.Key == requestEntry.Key);

            if (entry is null)
                cluster.Metadata.Add(new ClusterMetadataEntity
                {
                    ClusterId = cluster.Id,
                    Key = requestEntry.Key,
                    Value = requestEntry.Value,
                });
            else
                entry.Value = requestEntry.Value;
        }

        return cluster;
    }

    public static ClusterEntity ToEntity(Dictionary<string, string> metadata, ClusterEntity cluster)
    {
        var removed = new List<ClusterMetadataEntity>(cluster.Metadata);

        foreach ((string? key, string? value) in metadata)
        {
            ClusterMetadataEntity? entry =
                cluster.Metadata.Find(existing => string.Equals(existing.Key, key, StringComparison.Ordinal));

            if (entry is null)
            {
                cluster.Metadata.Add(new ClusterMetadataEntity
                {
                    ClusterId = cluster.Id,
                    Key = key,
                    Value = value,
                });

                continue;
            }

            entry.Value = value;
            removed.Remove(entry);
        }

        foreach (ClusterMetadataEntity? orphan in removed)
            cluster.Metadata.Remove(orphan);

        return cluster;
    }
}
