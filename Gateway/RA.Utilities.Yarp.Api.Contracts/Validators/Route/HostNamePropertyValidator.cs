using System;
using System.Text.RegularExpressions;
using FluentValidation;
using FluentValidation.Validators;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed partial class HostNamePropertyValidator<T>(string routeId) : PropertyValidator<T, string?>
{
    private const string PunycodePrefix = "xn--";

    // YARP hands hosts to EndpointRouting's HostMatcherPolicy, which only accepts
    // "host[:port]" with an optional wildcard prefix. Anything containing a scheme
    // or path throws InvalidOperationException when the route table is built.
    private static readonly Regex HostPattern = HostPatternRegex();

    public override string Name => "HostNameValidator";

    public override bool IsValid(ValidationContext<T> context, string? host)
    {
        context.MessageFormatter
            .AppendArgument("Host", host)
            .AppendArgument("RouteId", routeId);

        if (string.IsNullOrWhiteSpace(host))
        {
            context.MessageFormatter.AppendArgument("Reason",
                $"Empty host name has been set for route '{routeId}'.");
            return false;
        }

        if (host.Contains(PunycodePrefix, StringComparison.OrdinalIgnoreCase))
        {
            context.MessageFormatter.AppendArgument("Reason",
                $"Punycode host name '{host}' has been set for route '{routeId}'. Use the unicode host name instead.");
            return false;
        }

        if (!HostPattern.IsMatch(host))
        {
            context.MessageFormatter.AppendArgument("Reason",
                $"Host '{host}' has been set for route '{routeId}'. Use a host name with an optional port, for example 'example.com' or 'example.com:8080'. Schemes and paths are not allowed.");
            return false;
        }

        return true;
    }

    protected override string GetDefaultMessageTemplate(string errorCode) => "{Reason}";
    [GeneratedRegex(@"^(?:\[[0-9A-Fa-f:.]+\]|(?:\*\.)?[^\s:/?#@\\]+)(?::\d+)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex HostPatternRegex();
}
