using System;
using System.Collections.Generic;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class HealthCheckValidator : AbstractValidator<HealthCheckBaseContract>
{
    private readonly string _clusterId;
    private readonly HashSet<string> _availableDestinationsPolicies;
    private readonly HashSet<string> _activeHealthCheckPolicies;
    private readonly HashSet<string> _passiveHealthCheckPolicies;

    public HealthCheckValidator(
        string clusterId,
        HashSet<string> availableDestinationsPolicies,
        HashSet<string> activeHealthCheckPolicies,
        HashSet<string> passiveHealthCheckPolicies
    )
    {
        _clusterId = clusterId;
        _availableDestinationsPolicies = availableDestinationsPolicies;
        _activeHealthCheckPolicies = activeHealthCheckPolicies;
        _passiveHealthCheckPolicies = passiveHealthCheckPolicies;

        RuleFor(h => h.AvailableDestinationsPolicy)
            .Must(HasMatchingAvailableDestinationsPolicy)
            .WithMessage(NoMatchingAvailableDestinationsPolicy)
            .MaximumLength(HealthCheckConstrains.AvailableDestinationsPolicyMaxLength)
            .WithMessage($"AvailableDestinationsPolicy must be at most {HealthCheckConstrains.AvailableDestinationsPolicyMaxLength} characters long.");

        When(h => h.Active is not null, () =>
        {
            RuleFor(h => h.Active!.Policy)
                .Must(HasMatchingActivePolicy)
                .WithMessage(NoMatchingActivePolicy)
                .MaximumLength(ActiveHealthCheckConstrains.PolicyMaxLength)
                .WithMessage($"Policy must be at most {ActiveHealthCheckConstrains.PolicyMaxLength} characters long.");

            RuleFor(h => h.Active!.Interval)
                .Must(interval => interval is null || interval.Value > TimeSpan.Zero)
                .WithMessage($"Destination probing interval set on the cluster '{_clusterId}' must be positive.");

            RuleFor(h => h.Active!.Timeout)
                .Must(timeout => timeout is null || timeout.Value > TimeSpan.Zero)
                .WithMessage($"Destination probing timeout set on the cluster '{_clusterId}' must be positive.");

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
                .Must(HasMatchingPassivePolicy)
                .WithMessage(NoMatchingPassivePolicy);

            RuleFor(h => h.Passive!.ReactivationPeriod)
                .Must(period => period is null || period.Value > TimeSpan.Zero)
                .WithMessage($"Unhealthy destination reactivation period set on the cluster '{_clusterId}' must be positive.");
        });
    }

    private bool HasMatchingAvailableDestinationsPolicy(string? policy) =>
        _availableDestinationsPolicies.Contains(
            Effective(policy, HealthCheckConstants.AvailableDestinations.HealthyOrPanic));

    private bool HasMatchingActivePolicy(string? policy) =>
        _activeHealthCheckPolicies.Contains(
            Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures));

    private bool HasMatchingPassivePolicy(string? policy) =>
        _passiveHealthCheckPolicies.Contains(
            Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate));

    private string NoMatchingAvailableDestinationsPolicy(HealthCheckBaseContract health) =>
        $"No matching {nameof(IAvailableDestinationsPolicy)} found for the available destinations policy " +
        $"'{Effective(health.AvailableDestinationsPolicy, HealthCheckConstants.AvailableDestinations.HealthyOrPanic)}' " +
        $"set on the cluster '{_clusterId}'.";

    private string NoMatchingActivePolicy(HealthCheckBaseContract _, string? policy) =>
        $"No matching {nameof(IActiveHealthCheckPolicy)} found for the active health check policy name " +
        $"'{Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures)}' " +
        $"set on the cluster '{_clusterId}'.";

    private string NoMatchingPassivePolicy(HealthCheckBaseContract _, string? policy) =>
        $"No matching {nameof(IPassiveHealthCheckPolicy)} found for the passive health check policy name " +
        $"'{Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate)}' " +
        $"set on the cluster '{_clusterId}'.";

    private static string Effective(string? policy, string defaultPolicy) =>
        string.IsNullOrEmpty(policy) ? defaultPolicy : policy;
}
