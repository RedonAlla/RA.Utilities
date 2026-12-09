using System;
using FluentValidation;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class TimeoutPolicyValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidTimeoutPolicy(
          Func<T, string?> routeIdSelector,
          IOptionsMonitor<RequestTimeoutOptions> timeoutOptions,
          string reservedName = "disable"
        ) =>
          ruleBuilder.SetValidator(
              new TimeoutPolicyNamePropertyValidator<T>(routeIdSelector, timeoutOptions, reservedName));
    }
}
