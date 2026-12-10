using System;
using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class HealthCheckContractValidator : AbstractValidator<HealthCheckBaseContract>
{
    private readonly HashSet<string> _availableDestinationsPolicies;
    private readonly HashSet<string> _activeHealthCheckPolicies;
    private readonly HashSet<string> _passiveHealthCheckPolicies;

    public HealthCheckContractValidator(
        IEnumerable<IAvailableDestinationsPolicy> availableDestinationsPolicies,
        IEnumerable<IActiveHealthCheckPolicy> activeHealthCheckPolicies,
        IEnumerable<IPassiveHealthCheckPolicy> passiveHealthCheckPolicies
    )
    {
        ArgumentNullException.ThrowIfNull(availableDestinationsPolicies);
        ArgumentNullException.ThrowIfNull(activeHealthCheckPolicies);
        ArgumentNullException.ThrowIfNull(passiveHealthCheckPolicies);

        _availableDestinationsPolicies = ToNameSet(availableDestinationsPolicies.Select(policy => policy.Name));
        _activeHealthCheckPolicies = ToNameSet(activeHealthCheckPolicies.Select(policy => policy.Name));
        _passiveHealthCheckPolicies = ToNameSet(passiveHealthCheckPolicies.Select(policy => policy.Name));

        RuleFor(h => h.AvailableDestinationsPolicy)
            .MaximumLength(HealthCheckConstrains.AvailableDestinationsPolicyMaxLength)
            .WithMessage($"AvailableDestinationsPolicy must be at most {HealthCheckConstrains.AvailableDestinationsPolicyMaxLength} characters long.")
            .Must(HaveMatchingAvailableDestinationsPolicy)
            .WithMessage((_, policy) =>
                $"No matching {nameof(IAvailableDestinationsPolicy)} found for the available destinations policy " +
                $"'{Effective(policy, HealthCheckConstants.AvailableDestinations.HealthyOrPanic)}'.");

        When(h => h.Active is not null, () =>
        {
            RuleFor(h => h.Active!.Policy)
                .MaximumLength(ActiveHealthCheckConstrains.PolicyMaxLength)
                .WithMessage($"Policy must be at most {ActiveHealthCheckConstrains.PolicyMaxLength} characters long.")
                .Must(HaveMatchingActivePolicy)
                .WithMessage((_, policy) =>
                    $"No matching {nameof(IActiveHealthCheckPolicy)} found for the active health check policy name " +
                    $"'{Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures)}'.");

            RuleFor(h => h.Active!.Interval)
                .Must(interval => interval is null || interval.Value > TimeSpan.Zero)
                .WithMessage("Destination probing interval must be positive.");

            RuleFor(h => h.Active!.Timeout)
                .Must(timeout => timeout is null || timeout.Value > TimeSpan.Zero)
                .WithMessage("Destination probing timeout must be positive.");

            RuleFor(h => h.Active!.Path)
                .MaximumLength(ActiveHealthCheckConstrains.PathMaxLength)
                .WithMessage($"Path must be at most {ActiveHealthCheckConstrains.PathMaxLength} characters long.");

            RuleFor(h => h.Active!.Query)
                .MaximumLength(ActiveHealthCheckConstrains.QueryMaxLength)
                .WithMessage($"Query must be at most {ActiveHealthCheckConstrains.QueryMaxLength} characters long.")
                .Must(query => query is null || query.StartsWith('?'))
                .WithMessage("Query must start with '?'.");
        });

        When(h => h.Passive is not null, () =>
        {
            RuleFor(h => h.Passive!.Policy)
                .MaximumLength(PassiveHealthCheckConstants.PolicyMaxLength)
                .WithMessage($"Policy must be at most {PassiveHealthCheckConstants.PolicyMaxLength} characters long.")
                .Must(HaveMatchingPassivePolicy)
                .WithMessage((_, policy) =>
                    $"No matching {nameof(IPassiveHealthCheckPolicy)} found for the passive health check policy name " +
                    $"'{Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate)}'.");

            RuleFor(h => h.Passive!.ReactivationPeriod)
                .Must(period => period is null || period.Value > TimeSpan.Zero)
                .WithMessage("Unhealthy destination reactivation period must be positive.");
        });
    }

    private static HashSet<string> ToNameSet(IEnumerable<string> names) =>
        names.ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static string Effective(string? policy, string defaultPolicy) =>
        string.IsNullOrEmpty(policy) ? defaultPolicy : policy;

    private bool HaveMatchingAvailableDestinationsPolicy(string? policy) =>
        _availableDestinationsPolicies.Contains(
            Effective(policy, HealthCheckConstants.AvailableDestinations.HealthyOrPanic));

    private bool HaveMatchingActivePolicy(string? policy) =>
        _activeHealthCheckPolicies.Contains(
            Effective(policy, HealthCheckConstants.ActivePolicy.ConsecutiveFailures));

    private bool HaveMatchingPassivePolicy(string? policy) =>
        _passiveHealthCheckPolicies.Contains(
            Effective(policy, HealthCheckConstants.PassivePolicy.TransportFailureRate));
}
