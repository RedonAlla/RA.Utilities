using System;
using FluentValidation;
using Microsoft.AspNetCore.Cors.Infrastructure;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class CorsPolicyValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidCorsPolicy(
            ICorsPolicyProvider policyProvider,
            Func<T, string?> routeIdSelector)
        {
            return ruleBuilder.SetAsyncValidator(
                new CorsPolicyPropertyValidator<T>(policyProvider, routeIdSelector));
        }
    }
}
