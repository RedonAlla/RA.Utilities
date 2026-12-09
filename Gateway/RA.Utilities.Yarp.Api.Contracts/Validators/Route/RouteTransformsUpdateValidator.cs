using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteTransformsUpdateValidator : AbstractValidator<RouteTransformContract[]>
{
    public RouteTransformsUpdateValidator()
    {
        RuleForEach(transforms => transforms)
            .SetValidator(new RouteTransformContractValidator());

        RuleFor(transforms => transforms)
            .Must(HaveUniqueEntries)
            .WithMessage("Position and Key combinations must be unique.");
    }

    private static bool HaveUniqueEntries(RouteTransformContract[]? transforms) =>
        transforms is null
        || transforms
            .Select(transform => (transform.Position, transform.Key))
            .Distinct()
            .Count() == transforms.Length;
}
