using System;
using System.Collections.Generic;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.Extensions.Options;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class TimeoutPolicyNamePropertyValidator<T>(
    Func<T, string?> routeIdSelector,
    IOptionsMonitor<RequestTimeoutOptions> timeoutOptions,
    string reservedName = TimeoutPolicyNamePropertyValidator<T>.DefaultReservedName
  ) : PropertyValidator<T, string?>
{
    private const string DefaultReservedName = "disable";

    public override string Name => "TimeoutPolicyNameValidator";

    public override bool IsValid(ValidationContext<T> context, string? policyName)
    {
        // The policy is optional.
        if (string.IsNullOrEmpty(policyName))
            return true;

        IDictionary<string, RequestTimeoutPolicy> policies = timeoutOptions.CurrentValue.Policies;
        string routeId = routeIdSelector(context.InstanceToValidate)!;

        context.MessageFormatter
            .AppendArgument("PolicyName", policyName)
            .AppendArgument("RouteId", routeId);

        if (string.Equals(reservedName, policyName, StringComparison.OrdinalIgnoreCase))
        {
            if (!policies.ContainsKey(policyName))
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"The application has registered a timeout policy named '{policyName}' " +
                "that conflicts with the reserved timeout policy name used on this route. " +
                "The registered policy name needs to be changed for this route to function.");
            return false;
        }

        if (policies.ContainsKey(policyName))
            return true;

        context.MessageFormatter.AppendArgument("Reason",
            $"Timeout policy '{policyName}' not found for route '{routeId}'.");

        return false;
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";
}