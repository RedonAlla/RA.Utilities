using System.Collections.Generic;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class HttpMethodsValidatorExtensions
{
    extension<T>(IRuleBuilder<T, IReadOnlyList<string>?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, IReadOnlyList<string>?> MustBeValidHttpMethods(
            string routeId,
            IEnumerable<string>? validMethods = null)
        {
            return ruleBuilder.SetValidator(
                new HttpMethodsPropertyValidator<T>(routeId, validMethods));
        }
    }
}
