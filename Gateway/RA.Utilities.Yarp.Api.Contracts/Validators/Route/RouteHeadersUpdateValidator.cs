using System;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteHeadersUpdateValidator : AbstractValidator<RouteHeaderBaseContract[]>
{
    public RouteHeadersUpdateValidator()
    {
        RuleForEach(headers => headers)
            .SetValidator(new RouteHeaderValidator());

        RuleFor(headers => headers)
            .Must(HaveUniqueNames)
            .WithMessage("Header names must be unique (case-insensitive).");
    }

    private static bool HaveUniqueNames(RouteHeaderBaseContract[]? headers) =>
        headers is null
        || headers
            .Select(header => header.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() == headers.Length;
}
