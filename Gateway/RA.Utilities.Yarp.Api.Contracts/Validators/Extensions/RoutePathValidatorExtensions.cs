using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class RoutePathValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidRoutePath(string routeId) =>
          ruleBuilder.SetValidator(new RoutePathPropertyValidator<T>(routeId));
    }
}
