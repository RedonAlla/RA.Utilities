using System;
using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class RateLimiterPolicyValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidRateLimiterPolicy(
            Func<T, string?> routeIdSelector,
            IOptionsMonitor<RateLimiterOptions> rateLimiterOptions) =>
            ruleBuilder.SetValidator(
                new RateLimiterPolicyPropertyValidator<T>(routeIdSelector, rateLimiterOptions));
    }
}
