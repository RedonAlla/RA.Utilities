using System;
using System.Collections.Generic;
using FluentValidation;
using FluentValidation.Validators;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class HttpMethodsPropertyValidator<T>(
    string routeId,
    IEnumerable<string>? validMethods = null
  ) : PropertyValidator<T, IReadOnlyList<string>?>
{
    private static readonly HashSet<string> DefaultValidMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "HEAD", "OPTIONS", "GET", "PUT", "POST", "PATCH", "DELETE", "TRACE", "QUERY",
    };

    private readonly HashSet<string> _validMethods = validMethods is null
            ? DefaultValidMethods
            : new HashSet<string>(validMethods, StringComparer.OrdinalIgnoreCase);

    public override string Name => "HttpMethodsValidator";

    public override bool IsValid(ValidationContext<T> context, IReadOnlyList<string>? methods)
    {
        // Methods are optional.
        if (methods is null)
            return true;

        var seenMethods = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // One validator call can report several failures, so failures are added
        // directly to the context instead of returning a single message.
        foreach (string method in methods)
        {
            if (!seenMethods.Add(method))
            {
                context.AddFailure(
                    $"Duplicate HTTP method '{method}' for route '{routeId}'.");

                continue;
            }

            if (!_validMethods.Contains(method))
            {
                context.AddFailure(
                    $"Unsupported HTTP method '{method}' has been set for route '{routeId}'.");
            }
        }

        // Failures were already recorded on the context, so the validator itself reports success
        // to avoid a second, generic failure.
        return true;
    }

    protected override string GetDefaultMessageTemplate(string errorCode) =>
        "HTTP methods for route '{RouteId}' are invalid.";
}
