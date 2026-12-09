using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class HostNameValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidHostName(string routeId) =>
          ruleBuilder.SetValidator(new HostNamePropertyValidator<T>(routeId));
    }
}
