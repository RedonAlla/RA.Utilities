using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteQueryParameterValidator : AbstractValidator<RouteQueryParameterBaseContract>
{
    public RouteQueryParameterValidator(string routeId)
    {
        RuleFor(parameter => parameter.Name)
          .NotEmpty()
          .WithMessage($"Query parameter name it is is missing for route {routeId}")
          .MinimumLength(RouteQueryParameterConstants.NameMinLength)
          .WithMessage($"Name must be at least {RouteQueryParameterConstants.NameMinLength} characters long at route {routeId}.")
          .MaximumLength(RouteQueryParameterConstants.NameMaxLength)
          .WithMessage($"Name must be at most {RouteQueryParameterConstants.NameMaxLength} characters long. {routeId}");

        RuleFor(p => p.Values)
          .Must(values => values is { Length: > 0 })
          .When(p => p.Mode != QueryParameterMatchMode.Exists)
          .WithMessage(p =>
            $"No query parameter values were set on route query parameter '{p.Name}' for route '{routeId}'."
          );

        RuleFor(p => p.Values)
          .Must(values => values is null || values.Length == 0)
          .When(p => p.Mode == QueryParameterMatchMode.Exists)
          .WithMessage(p =>
            $"Query parameter values where set when using mode '{nameof(QueryParameterMatchMode.Exists)}' on route query parameter '{p.Name}' for route '{routeId}'."
          );

        RuleFor(parameter => parameter.Mode)
          .IsInEnum()
          .When(parameter => parameter.Mode.HasValue);
    }
}
