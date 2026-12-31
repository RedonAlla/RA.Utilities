using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteContractValidator : AbstractValidator<RouteContract>
{
    public RouteContractValidator(
      IAuthorizationPolicyProvider policyProvider,
      ICorsPolicyProvider corsPolicyProvider,
      IOptionsMonitor<RequestTimeoutOptions> timeoutOptions,
      IOptionsMonitor<RateLimiterOptions> rateLimiterOptions,
      IOptionsMonitor<OutputCacheOptions> outputCacheOptions
    )
    {
        RuleFor(x => x.RouteId)
          .NotEmpty()
          .WithMessage("RouteId is required.")
          .Length(RouteConstants.RouteIdMinLength, RouteConstants.RouteIdMaxLength)
          .WithMessage($"RouteId must be between {RouteConstants.RouteIdMinLength} and {RouteConstants.RouteIdMaxLength} characters long.");

        RuleFor(x => x.Match)
          .NotNull()
          .WithMessage("Match is required.");

        When(x => x.Match is not null, () =>
            RuleFor(x => x.Match!)
                .SetValidator(x => new RouteMatchValidator(x.RouteId!))
        );

        RuleFor(x => x.AuthorizationPolicy)
          .MaximumLength(RouteConstants.AuthorizationPolicyMaxLength)
          .WithMessage($"AuthorizationPolicy must be at most {RouteConstants.AuthorizationPolicyMaxLength} characters long.")
          .MustBeValidAuthorizationPolicy(policyProvider, x => x.RouteId);

        RuleFor(x => x.RateLimiterPolicy)
          .MaximumLength(RouteConstants.RateLimiterPolicyMaxLength)
          .WithMessage($"RateLimiterPolicy must be at most {RouteConstants.RateLimiterPolicyMaxLength} characters long.")
          .MustBeValidRateLimiterPolicy(x => x.RouteId, rateLimiterOptions);

        RuleFor(x => x.OutputCachePolicy)
          .MaximumLength(RouteConstants.OutputCachePolicyMaxLength)
          .WithMessage($"OutputCachePolicy must be at most {RouteConstants.OutputCachePolicyMaxLength} characters long.")
          .MustBeValidOutputCachePolicy(x => x.RouteId, outputCacheOptions);

        RuleFor(x => x.TimeoutPolicy)
          .MaximumLength(RouteConstants.TimeoutPolicyMaxLength)
          .WithMessage($"TimeoutPolicy must be at most {RouteConstants.TimeoutPolicyMaxLength} characters long.")
          .MustBeValidTimeoutPolicy(x => x.RouteId, timeoutOptions);

        RuleFor(x => x.Timeout)
          .Must(t => t!.Value.TotalMilliseconds > 0)
          .WithMessage(x =>
              $"The Timeout value '{x.Timeout}' is invalid for route '{x.RouteId}'. The Timeout must be greater than zero milliseconds.")
          .When(x => x.Timeout.HasValue);

        RuleFor(x => x.Timeout)
          .Must((route, _) => string.IsNullOrEmpty(route.TimeoutPolicy))
          .WithMessage(x => $"Route '{x.RouteId}' cannot specify both Timeout and TimeoutPolicy.")
          .When(x => x.Timeout.HasValue);

        RuleFor(x => x.CorsPolicy)
          .MaximumLength(RouteConstants.CorsPolicyMaxLength)
          .WithMessage($"CorsPolicy must be at most {RouteConstants.CorsPolicyMaxLength} characters long.")
          .MustBeValidCorsPolicy(corsPolicyProvider, x => x.RouteId);

        RuleFor(x => x.Transforms)
          .Custom((transforms, context) =>
          {
              if (transforms is null)
                  return;

              for (int index = 0; index < transforms.Length; index++)
              {
                  Dictionary<string, string> transform = transforms[index];

                  if (transform.Count == 0)
                  {
                      context.AddFailure($"Transforms[{index}]", "Transforms cannot be empty.");
                      continue;
                  }

                  if (transform.Any(pair => string.IsNullOrWhiteSpace(pair.Key) || pair.Value is null))
                      context.AddFailure($"Transforms[{index}]", "Transform entries require a name and a value.");
              }
          });

        RuleFor(x => x.Metadata)
          .MustBeValidMetadata();
    }
}
