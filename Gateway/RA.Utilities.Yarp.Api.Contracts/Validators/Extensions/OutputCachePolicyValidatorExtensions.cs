using System;
using FluentValidation;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

internal static class OutputCachePolicyValidatorExtensions
{
    extension<T>(IRuleBuilder<T, string?> ruleBuilder)
    {
        public IRuleBuilderOptions<T, string?> MustBeValidOutputCachePolicy(
            Func<T, string?> routeIdSelector,
            IOptionsMonitor<OutputCacheOptions> outputCacheOptions) =>
            ruleBuilder.SetValidator(
                new OutputCachePolicyPropertyValidator<T>(routeIdSelector, outputCacheOptions));
    }
}
