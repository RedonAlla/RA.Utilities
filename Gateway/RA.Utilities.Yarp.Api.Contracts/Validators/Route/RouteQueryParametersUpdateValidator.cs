using System;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteQueryParametersUpdateValidator : AbstractValidator<RouteQueryParameterBaseContract[]>
{
    public RouteQueryParametersUpdateValidator()
    {
        RuleForEach(parameters => parameters)
            .SetValidator(new RouteQueryParameterContractValidator());

        RuleFor(parameters => parameters)
            .Must(HaveUniqueNames)
            .WithMessage("Query parameter names must be unique (case-insensitive).");
    }

    private static bool HaveUniqueNames(RouteQueryParameterBaseContract[] parameters) =>
        parameters
            .Select(parameter => parameter.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() == parameters.Length;
}
