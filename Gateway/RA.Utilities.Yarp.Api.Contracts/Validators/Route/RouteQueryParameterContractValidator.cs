using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteQueryParameterContractValidator : AbstractValidator<RouteQueryParameterBaseContract>
{
    public RouteQueryParameterContractValidator()
    {
        RuleFor(parameter => parameter.Name)
            .NotEmpty()
            .WithMessage("Query parameter name is required.")
            .MinimumLength(RouteQueryParameterConstants.NameMinLength)
            .WithMessage($"Name must be at least {RouteQueryParameterConstants.NameMinLength} characters long.")
            .MaximumLength(RouteQueryParameterConstants.NameMaxLength)
            .WithMessage($"Name must be at most {RouteQueryParameterConstants.NameMaxLength} characters long.");

        RuleFor(parameter => parameter.Values)
            .Must(values => values is { Length: > 0 })
            .When(parameter => (parameter.Mode ?? QueryParameterMatchMode.Exact) != QueryParameterMatchMode.Exists)
            .WithMessage(parameter =>
                $"No query parameter values were set on query parameter '{parameter.Name}'.");

        RuleFor(parameter => parameter.Values)
            .Must(values => values is null || values.Length == 0)
            .When(parameter => parameter.Mode == QueryParameterMatchMode.Exists)
            .WithMessage(parameter =>
                $"Query parameter values were set when using mode '{QueryParameterMatchMode.Exists}' on query parameter '{parameter.Name}'.");

        RuleFor(parameter => parameter.Mode)
            .IsInEnum()
            .When(parameter => parameter.Mode.HasValue);
    }
}
