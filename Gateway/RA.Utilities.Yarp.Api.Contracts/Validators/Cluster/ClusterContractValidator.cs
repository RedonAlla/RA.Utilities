using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.LoadBalancing;
using Yarp.ReverseProxy.SessionAffinity;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class ClusterContractValidator : AbstractValidator<ClusterContract>
{
    private readonly HashSet<string> _availableDestinationsPolicies;
    private readonly HashSet<string> _activeHealthCheckPolicies;
    private readonly HashSet<string> _passiveHealthCheckPolicies;
    private readonly IYarpDataStore _dataStore;

    public ClusterContractValidator(
      IEnumerable<IAvailableDestinationsPolicy> availableDestinationsPolicies,
      IEnumerable<ILoadBalancingPolicy> loadBalancingPolicies,
      IEnumerable<IAffinityFailurePolicy> affinityFailurePolicies,
      IEnumerable<IActiveHealthCheckPolicy> activeHealthCheckPolicies,
      IEnumerable<IPassiveHealthCheckPolicy> passiveHealthCheckPolicies,
      IYarpDataStore dataStore
    )
    {
        ArgumentNullException.ThrowIfNull(availableDestinationsPolicies);
        ArgumentNullException.ThrowIfNull(activeHealthCheckPolicies);
        ArgumentNullException.ThrowIfNull(passiveHealthCheckPolicies);
        ArgumentNullException.ThrowIfNull(dataStore);

        _availableDestinationsPolicies = ToNameSet(availableDestinationsPolicies.Select(p => p.Name));
        _activeHealthCheckPolicies = ToNameSet(activeHealthCheckPolicies.Select(p => p.Name));
        _passiveHealthCheckPolicies = ToNameSet(passiveHealthCheckPolicies.Select(p => p.Name));
        _dataStore = dataStore;

        RuleFor(x => x.ClusterId)
          .NotEmpty()
          .WithMessage("Cluster Id it is required.")
          .MinimumLength(ClusterConstants.MinLength)
          .WithMessage($"Cluster Id should me min {ClusterConstants.MinLength} char length.")
          .MaximumLength(ClusterConstants.MaxLength)
          .WithMessage($"Cluster Id should me max {ClusterConstants.MaxLength} char length.")
          .MustAsync(ClusterIdMustBeUniqueAsync)
          .WithMessage("Cluster Id must be unique (case-sensitive).");

        When(d => !string.IsNullOrWhiteSpace(d.LoadBalancingPolicy), () =>
            RuleFor(x => x.LoadBalancingPolicy)
                .MustBeRegistered(loadBalancingPolicies)
                .MaximumLength(ClusterConstants.LoadBalancingPolicyMaxLength)
        );

        RuleForEach(x => x.Destinations)
          .SetValidator((cluster, destination) => new DestinationValidator(GetSiblingDestinationNames(cluster, destination)))
          .When(x => x.Destinations is not null);

        RuleFor(x => x.SessionAffinity!)
          .SetValidator(c => new SessionAffinityValidator(c.ClusterId!, affinityFailurePolicies))
          .When(x => x.SessionAffinity is not null);

        RuleFor(x => x.HealthCheck!)
          .SetValidator(x => new HealthCheckValidator(x.ClusterId!, _availableDestinationsPolicies, _activeHealthCheckPolicies, _passiveHealthCheckPolicies))
          .When(x => x.HealthCheck is not null);

        RuleFor(x => x.HttpClient!)
            .SetValidator(x => new HttpClientValidator<HttpClientBaseContract>(x.ClusterId!))
            .When(x => x.HttpClient is not null);

        When(cluster => cluster.HttpRequest is not null, () =>
            RuleFor(x => x.HttpRequest!)
                .SetValidator(x => new ForwarderContractValidator<ForwarderRequestBaseContract>())
                .When(x => x.HttpRequest is not null)
        );

        RuleFor(x => x.Metadata)
            .MustBeValidMetadata();
    }

    private static HashSet<string> ToNameSet(IEnumerable<string> names) =>
      names.ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static HashSet<string> GetSiblingDestinationNames(
        ClusterContract cluster,
        DestinationBaseContract destination)
    {
        DestinationBaseContract[] destinations = cluster.Destinations ?? [];
        int currentIndex = Array.IndexOf(destinations, destination);

        return destinations
            .Where((_, index) => index != currentIndex)
            .Select(other => other.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    private async Task<bool> ClusterIdMustBeUniqueAsync(
        ClusterContract model,
        string clusterId,
        ValidationContext<ClusterContract> context,
        CancellationToken cancellationToken
    ) =>
        !await _dataStore.Clusters.AnyAsync(c => c.ClusterId == clusterId, cancellationToken);
}
