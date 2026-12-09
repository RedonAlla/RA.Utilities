using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteHeaderUpdateContractValidator : AbstractValidator<RouteHeaderUpdateContract>
{
    public RouteHeaderUpdateContractValidator()
    {
        RuleFor(h => h.Values)
            .Must(v => v is { Length: > 0 })
            .When(h => (h.Mode ?? HeaderMatchMode.ExactHeader) is not (HeaderMatchMode.Exists or HeaderMatchMode.NotExists))
            .WithMessage("No header values were set for the route header.");

        RuleFor(h => h.Values)
            .Must(v => v is null || v.Length == 0)
            .When(h => h.Mode is HeaderMatchMode.Exists or HeaderMatchMode.NotExists)
            .WithMessage(h => $"Header values were set when using mode '{h.Mode}'.");

        RuleFor(h => h.Mode)
            .IsInEnum()
            .When(h => h.Mode.HasValue);
    }
}
