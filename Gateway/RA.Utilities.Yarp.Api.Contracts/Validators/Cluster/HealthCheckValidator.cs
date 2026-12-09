using System;
using System.Collections.Generic;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class HealthCheckValidator : AbstractValidator<HealthCheckBaseContract>
{
    public HealthCheckValidator(
        string clusterId,
        HashSet<string> availableDestinationsPolicies,
        HashSet<string> activeHealthCheckPolicies,
        HashSet<string> passiveHealthCheckPolicies
    )
    {
        RuleFor(h => h.AvailableDestinationsPolicy)
            .Must(health => availableDestinationsPolicies.Contains(
                Effective(health, HealthCheckConstants.AvailableDestinations.HealthyOrPanic))
            )
            .WithMessage(health =>
                $"No matching {nameof(IAvailableDestinationsPolicy)} found for the available destinations policy " +
                $"'{Effective(health.AvailableDestinationsPolicy, HealthCheckConstants.AvailableDestinations.HealthyOrPanic)}' " +
                $"set on the cluster '{clusterId}'."
            )
            .MaximumLength(HealthCheckConstrains.AvailableDestinationsPolicyMaxLength)
            .WithMessage($"AvailableDestinationsPolicy must be at most {HealthCheckConstrains.AvailableDestinationsPolicyMaxLength} characters long.");

        When(h => h.Active is not null, () =>
        {
            RuleFor(h => h.Active!.Policy)
                .Must(policy => activeHealthCheckPolicies.Contains(
                    Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures))
                )
                .WithMessage((cluster, policy) =>
                    $"No matching {nameof(IActiveHealthCheckPolicy)} found for the active health check policy name " +
                    $"'{Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures)}' " +
                    $"set on the cluster '{clusterId}'."
                )
                .MaximumLength(ActiveHealthCheckConstrains.PolicyMaxLength)
                .WithMessage($"Policy must be at most {ActiveHealthCheckConstrains.PolicyMaxLength} characters long.");

            RuleFor(h => h.Active!.Interval)
                .Must(interval => interval is null || interval > TimeSpan.Zero)
                .WithMessage($"Destination probing interval set on the cluster '{clusterId}' must be positive.");

            RuleFor(h => h.Active!.Timeout)
                .Must(timeout => timeout is null || timeout > TimeSpan.Zero)
                .WithMessage($"Destination probing timeout set on the cluster '{clusterId}' must be positive.");

            RuleFor(h => h.Active!.Path)
                .MaximumLength(ActiveHealthCheckConstrains.PathMaxLength)
                .WithMessage($"Path must be at most {ActiveHealthCheckConstrains.PathMaxLength} characters long.");

            RuleFor(h => h.Active!.Query)
                .MaximumLength(ActiveHealthCheckConstrains.QueryMaxLength)
                .WithMessage($"Query must be at most {ActiveHealthCheckConstrains.QueryMaxLength} characters long.")
                .Must(h => h is null || h.StartsWith('?'))
                .WithMessage("Query must start with '?'.");
        });

        When(h => h.Passive is not null, () =>
        {
            RuleFor(h => h.Passive!.Policy)
                .MaximumLength(PassiveHealthCheckConstants.PolicyMaxLength)
                .WithMessage($"Policy must be at most {PassiveHealthCheckConstants.PolicyMaxLength} characters long.")
                .Must(policy => passiveHealthCheckPolicies.Contains(
                    Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate))
                )
                .WithMessage((cluster, policy) =>
                    $"No matching {nameof(IPassiveHealthCheckPolicy)} found for the passive health check policy name " +
                    $"'{Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate)}' " +
                    $"set on the cluster '{clusterId}'."
                );

            RuleFor(h => h.Passive!.ReactivationPeriod)
                .Must(period => period is null || period > TimeSpan.Zero)
                .WithMessage($"Unhealthy destination reactivation period set on the cluster '{clusterId}' must be positive.");
        });
    }

    private static string Effective(string? policy, string defaultPolicy) =>
        string.IsNullOrEmpty(policy) ? defaultPolicy : policy;
}
