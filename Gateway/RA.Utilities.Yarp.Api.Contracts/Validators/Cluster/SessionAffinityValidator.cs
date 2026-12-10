using System;
using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using Yarp.ReverseProxy.SessionAffinity;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class SessionAffinityValidator : AbstractValidator<SessionAffinityBaseContract>
{
    private readonly HashSet<string> _affinityFailurePolicies;

    public SessionAffinityValidator(string clusterId, IEnumerable<IAffinityFailurePolicy> affinityFailurePolicies)
    {
        ArgumentNullException.ThrowIfNull(affinityFailurePolicies);
        _affinityFailurePolicies = affinityFailurePolicies
            .Select(p => p.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        RuleFor(a => a.Policy)
            .MaximumLength(SessionAffinityConstrain.PolicyMaxLength)
            .WithMessage($"Policy must be at most {SessionAffinityConstrain.PolicyMaxLength} characters long.");

        RuleFor(a => a.FailurePolicy)
            .MaximumLength(SessionAffinityConstrain.FailurePolicyMaxLength)
            .WithMessage($"FailurePolicy must be at most {SessionAffinityConstrain.FailurePolicyMaxLength} characters long.")
            .Must(HaveMatchingPolicy)
            .WithMessage((s, policy) =>
                $"No matching {nameof(IAffinityFailurePolicy)} found for the affinity failure policy name " +
                $"'{EffectivePolicy(policy)}' set on the cluster '{clusterId}'."
            );

        RuleFor(a => a.AffinityKeyName)
            .NotEmpty()
            .WithMessage($"Affinity key name set on the cluster '{clusterId}' must not be null.")
            .MinimumLength(SessionAffinityConstrain.AffinityKeyNameMinLength)
            .WithMessage($"Affinity key at minimum {SessionAffinityConstrain.AffinityKeyNameMinLength} characters long.")
            .MaximumLength(SessionAffinityConstrain.AffinityKeyNameMaxLength)
            .WithMessage($"Affinity key must be at most {SessionAffinityConstrain.AffinityKeyNameMaxLength} characters long.");

        When(a => a.Cookie is not null, () =>
        {
            RuleFor(a => a.Cookie!.Path)
                .MaximumLength(SessionAffinityCookieConstants.PathMaxLength)
                .WithMessage($"SessionAffinityCookie.Path must be at most {SessionAffinityCookieConstants.PathMaxLength} characters long.")
                .When(a => !string.IsNullOrWhiteSpace(a.Cookie!.Path));

            RuleFor(a => a.Cookie!.Domain)
                .MaximumLength(SessionAffinityCookieConstants.DomainMaxLength)
                .WithMessage($"SessionAffinityCookie.Domain must be at most {SessionAffinityCookieConstants.DomainMaxLength} characters long.")
                .When(a => !string.IsNullOrWhiteSpace(a.Cookie!.Domain));

            RuleFor(a => a.Cookie!.SecurePolicy)
                .IsInEnum();

            RuleFor(a => a.Cookie!.SameSite)
                .IsInEnum();

            RuleFor(a => a.Cookie!.Expiration)
                .Must(expiration => expiration is null || expiration.Value > TimeSpan.Zero)
                .WithMessage("Session affinity cookie expiration must be positive or null.");

            RuleFor(a => a.Cookie!.MaxAge)
                .Must(maxAge => maxAge is null || maxAge.Value > TimeSpan.Zero)
                .WithMessage("Session affinity cookie max-age must be positive or null.");
        });
    }

    private static string EffectivePolicy(string? policy) => string.IsNullOrEmpty(policy)
        ? SessionAffinityConstants.FailurePolicies.Redistribute
        : policy;

    private bool HaveMatchingPolicy(string? policy) =>
        _affinityFailurePolicies.Contains(EffectivePolicy(policy));
}
