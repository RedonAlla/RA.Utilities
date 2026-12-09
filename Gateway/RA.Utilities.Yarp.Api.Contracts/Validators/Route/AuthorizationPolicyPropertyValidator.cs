using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.Authorization;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class AuthorizationPolicyPropertyValidator<T>(
    IAuthorizationPolicyProvider policyProvider,
    Func<T, string?> routeIdSelector) : AsyncPropertyValidator<T, string?>
{
    private static readonly string[] ReservedPolicyNames = [
      "default",
      "anonymous"
    ];

    private readonly IAuthorizationPolicyProvider _policyProvider = policyProvider;
    private readonly Func<T, string?> _routeIdSelector = routeIdSelector;

    public override string Name => "AuthorizationPolicyValidator";

    public override async Task<bool> IsValidAsync(
        ValidationContext<T> context,
        string? policyName,
        CancellationToken cancellation)
    {
        if (string.IsNullOrEmpty(policyName))
            return true;

        string? routeId = _routeIdSelector(context.InstanceToValidate);
        bool isReserved = ReservedPolicyNames.Contains(policyName, StringComparer.OrdinalIgnoreCase);

        context.MessageFormatter
            .AppendArgument("PolicyName", policyName)
            .AppendArgument("RouteId", routeId);

        if (isReserved)
        {
            AuthorizationPolicy? policy = await _policyProvider.GetPolicyAsync(policyName);

            if (policy is null)
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"The application has registered an authorization policy named '{policyName}' " +
                "that conflicts with the reserved authorization policy name used on this route. " +
                "The registered policy name needs to be changed for this route to function.");

            return false;
        }

        try
        {
            AuthorizationPolicy? policy = await _policyProvider.GetPolicyAsync(policyName);

            if (policy is not null)
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"Authorization policy '{policyName}' not found for route '{routeId}'.");

            return false;
        }
        catch (Exception ex)
        {
            context.MessageFormatter.AppendArgument("Reason",
                $"Unable to retrieve the authorization policy '{policyName}' for route '{routeId}'. {ex.Message}");
            return false;
        }
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";
}
