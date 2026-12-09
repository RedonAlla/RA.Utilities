using System;
using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class ClusterPatchContractValidator : AbstractValidator<ClusterPatchContract>
{
    private readonly HashSet<string> _loadBalancingPolicies;

    public ClusterPatchContractValidator(IEnumerable<ILoadBalancingPolicy> loadBalancingPolicies)
    {
        ArgumentNullException.ThrowIfNull(loadBalancingPolicies);

        _loadBalancingPolicies = loadBalancingPolicies
          .Select(policy => policy.Name)
          .ToHashSet(StringComparer.OrdinalIgnoreCase);

        RuleFor(x => x.ClusterId)
          .NotEmpty()
          .WithMessage("Cluster Id it is required.")
          .MinimumLength(ClusterConstants.MinLength)
          .WithMessage($"Cluster Id should me min {ClusterConstants.MinLength} char length.")
          .MaximumLength(ClusterConstants.MaxLength)
          .WithMessage($"Cluster Id should me max {ClusterConstants.MaxLength} char length.");

        When(x => !string.IsNullOrWhiteSpace(x.LoadBalancingPolicy), () =>
            RuleFor(x => x.LoadBalancingPolicy)
            .Must(policy => _loadBalancingPolicies.Contains(policy!))
            .WithMessage("{PropertyName} must be registered.")
            .MaximumLength(ClusterConstants.LoadBalancingPolicyMaxLength)
        );
    }
}
