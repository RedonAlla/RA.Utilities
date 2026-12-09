using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteHeaderValidator : AbstractValidator<RouteHeaderBaseContract>
{
    public RouteHeaderValidator()
    {
        RuleFor(h => h.Name)
          .NotEmpty()
          .WithMessage("A null or empty route header name has been set for route.")
          .MinimumLength(RouteHeaderConstants.NameMinLength)
          .WithMessage($"Name must be at least {RouteHeaderConstants.NameMinLength} characters long.")
          .MaximumLength(RouteHeaderConstants.NameMaxLength)
          .WithMessage($"Name must be at most {RouteHeaderConstants.NameMaxLength} characters long.");

        RuleFor(h => h.Values)
                  .Must(v => v is { Length: > 0 })
                  .When(h => h.Mode is not (HeaderMatchMode.Exists or HeaderMatchMode.NotExists))
                  .WithMessage(h =>
                      $"No header values were set on route header '{h.Name}' for route headers.");

        RuleFor(h => h.Values)
            .Must(v => v is null || v.Length == 0)
            .When(h => h.Mode is HeaderMatchMode.Exists or HeaderMatchMode.NotExists)
            .WithMessage(h =>
                $"Header values were set when using mode '{h.Mode}' on route header '{h.Name}' for route.");

        RuleFor(header => header.Mode)
          .IsInEnum()
          .When(header => header.Mode.HasValue);
    }
}
