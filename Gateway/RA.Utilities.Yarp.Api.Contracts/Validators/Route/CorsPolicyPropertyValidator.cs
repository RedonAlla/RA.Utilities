using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class CorsPolicyPropertyValidator<T>(
    ICorsPolicyProvider policyProvider,
    Func<T, string?> routeIdSelector) : AsyncPropertyValidator<T, string?>
{
    private static readonly string[] ReservedPolicyNames = [
        "default",
        "disable"
    ];

    private readonly ICorsPolicyProvider _policyProvider = policyProvider;
    private readonly Func<T, string?> _routeIdSelector = routeIdSelector;

    public override string Name => "CorsPolicyValidator";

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
            CorsPolicy? reservedPolicy =
                await _policyProvider.GetPolicyAsync(new DefaultHttpContext(), policyName);

            if (reservedPolicy is null)
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"The application has registered a CORS policy named '{policyName}' " +
                "that conflicts with the reserved CORS policy name used on this route. " +
                "The registered policy name needs to be changed for this route to function.");

            return false;
        }

        try
        {
            CorsPolicy? policy = await _policyProvider.GetPolicyAsync(new DefaultHttpContext(), policyName);

            if (policy is not null)
                return true;

            context.MessageFormatter.AppendArgument("Reason",
                $"CORS policy '{policyName}' not found for route '{routeId}'.");

            return false;
        }
        catch (Exception ex)
        {
            context.MessageFormatter.AppendArgument("Reason",
                $"Unable to retrieve the CORS policy '{policyName}' for route '{routeId}'. {ex.Message}");

            return false;
        }
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";
}
