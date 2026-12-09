using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteQueryParameterUpdateContractValidator : AbstractValidator<RouteQueryParameterUpdateContract>
{
    public RouteQueryParameterUpdateContractValidator()
    {
        RuleFor(parameter => parameter.Values)
            .Must(values => values is { Length: > 0 })
            .When(parameter => (parameter.Mode ?? QueryParameterMatchMode.Exact) != QueryParameterMatchMode.Exists)
            .WithMessage("No query parameter values were set.");

        RuleFor(parameter => parameter.Values)
            .Must(values => values is null || values.Length == 0)
            .When(parameter => parameter.Mode == QueryParameterMatchMode.Exists)
            .WithMessage(parameter =>
                $"Query parameter values were set when using mode '{QueryParameterMatchMode.Exists}'.");

        RuleFor(parameter => parameter.Mode)
            .IsInEnum()
            .When(parameter => parameter.Mode.HasValue);
    }
}
