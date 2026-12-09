using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.Routing.Patterns;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RoutePathPropertyValidator<T>(string routeId) : PropertyValidator<T, string?>
{
    public override string Name => "RoutePathValidator";

    public override bool IsValid(ValidationContext<T> context, string? path)
    {
        // Path is optional when Host is specified.
        if (string.IsNullOrEmpty(path))
            return true;

        try
        {
            RoutePatternFactory.Parse(path);
            return true;
        }
        catch (RoutePatternException ex)
        {
            context.MessageFormatter
                .AppendArgument("Path", path)
                .AppendArgument("RouteId", routeId)
                .AppendArgument("Reason", ex.Message);

            return false;
        }
    }

    protected override string GetDefaultMessageTemplate(string errorCode) =>
        "Invalid path '{Path}' for route '{RouteId}'. {Reason}";
}
