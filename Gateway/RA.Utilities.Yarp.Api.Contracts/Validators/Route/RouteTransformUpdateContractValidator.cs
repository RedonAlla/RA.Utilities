using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteTransformUpdateContractValidator : AbstractValidator<RouteTransformUpdateContract>
{
    public RouteTransformUpdateContractValidator()
    {
        RuleFor(x => x.Value)
            .NotNull()
            .WithMessage("Value is required.");
    }
}
