using System;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class AuthorizationPolicyValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidAuthorizationPolicy(
          IAuthorizationPolicyProvider policyProvider,
          Func<T, string?> routeIdSelector)
        {
            return ruleBuilder.SetAsyncValidator(
                new AuthorizationPolicyPropertyValidator<T>(policyProvider, routeIdSelector));
        }
    }
}
