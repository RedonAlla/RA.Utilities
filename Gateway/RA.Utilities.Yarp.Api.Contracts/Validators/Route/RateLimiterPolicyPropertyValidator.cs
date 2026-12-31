using System;
using System.Collections;
using System.Reflection;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RateLimiterPolicyPropertyValidator<T>(
    Func<T, string?> routeIdSelector,
    IOptionsMonitor<RateLimiterOptions> rateLimiterOptions) : PropertyValidator<T, string?>
{
    private static readonly string[] ReservedPolicyNames =
    [
        "default",
        "disable"
    ];

#pragma warning disable S3011 // RateLimiterOptions does not expose its named policies publicly.
    private static readonly PropertyInfo? PolicyMapProperty =
        typeof(RateLimiterOptions).GetProperty("PolicyMap", BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly PropertyInfo? UnactivatedPolicyMapProperty =
        typeof(RateLimiterOptions).GetProperty("UnactivatedPolicyMap", BindingFlags.Instance | BindingFlags.NonPublic);
#pragma warning restore S3011

    public override string Name => "RateLimiterPolicyValidator";

    public override bool IsValid(ValidationContext<T> context, string? policyName)
    {
        if (string.IsNullOrEmpty(policyName))
            return true;

        string? routeId = routeIdSelector(context.InstanceToValidate);
        bool isRegistered = HasPolicy(rateLimiterOptions.CurrentValue, policyName);

        context.MessageFormatter
            .AppendArgument("PolicyName", policyName)
            .AppendArgument("RouteId", routeId);

        if (ReservedPolicyNames.Contains(policyName, StringComparer.OrdinalIgnoreCase))
        {
            if (!isRegistered)
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"The application has registered a RateLimiter policy named '{policyName}' " +
                "that conflicts with the reserved RateLimiter policy name used on this route. " +
                "The registered policy name needs to be changed for this route to function.");

            return false;
        }

        if (isRegistered)
            return true;

        context.MessageFormatter.AppendArgument("Reason",
            $"RateLimiter policy '{policyName}' not found for route '{routeId}'.");

        return false;
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";

    private static bool HasPolicy(RateLimiterOptions options, string policyName) =>
        ContainsPolicy(PolicyMapProperty, options, policyName)
        || ContainsPolicy(UnactivatedPolicyMapProperty, options, policyName);

    private static bool ContainsPolicy(PropertyInfo? property, RateLimiterOptions options, string policyName) =>
        property?.GetValue(options) is IDictionary policies && policies.Contains(policyName);
}
