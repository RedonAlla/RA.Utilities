using System;
using System.Collections;
using System.Reflection;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Options;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class OutputCachePolicyPropertyValidator<T>(
    Func<T, string?> routeIdSelector,
    IOptionsMonitor<OutputCacheOptions> outputCacheOptions) : PropertyValidator<T, string?>
{
    private static readonly PropertyInfo? NamedPoliciesProperty =
        typeof(OutputCacheOptions).GetProperty("NamedPolicies", BindingFlags.Instance | BindingFlags.NonPublic);

    public override string Name => "OutputCachePolicyValidator";

    public override bool IsValid(ValidationContext<T> context, string? policyName)
    {
        if (string.IsNullOrEmpty(policyName))
            return true;

        string? routeId = routeIdSelector(context.InstanceToValidate);

        context.MessageFormatter
            .AppendArgument("PolicyName", policyName)
            .AppendArgument("RouteId", routeId);

        if (HasPolicy(outputCacheOptions.CurrentValue, policyName))
            return true;

        context.MessageFormatter.AppendArgument("Reason",
            $"OutputCache policy '{policyName}' not found for route '{routeId}'.");

        return false;
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";

    private static bool HasPolicy(OutputCacheOptions options, string policyName) =>
        NamedPoliciesProperty?.GetValue(options) is IDictionary policies && policies.Contains(policyName);
}
