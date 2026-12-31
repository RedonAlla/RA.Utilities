using System;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteMatchValidator : AbstractValidator<RouteMatchBaseContract>
{
    public RouteMatchValidator(string routeId)
    {
        RuleFor(x => x)
          .Custom((match, context) =>
          {
              if (string.IsNullOrWhiteSpace(match.Path)
              && (match.Hosts?.Length ?? 0) == 0
              && (match.Methods?.Length ?? 0) == 0)
              {
                  context.AddFailure(
                nameof(RouteMatchBaseContract.Path),
                $"At least one match condition (path, hosts or methods) is required for route '{routeId}'.");
              }
          });

        RuleFor(x => x.Methods)
          .MustBeValidHttpMethods(routeId);

        RuleForEach(x => x.Hosts)
          .MustBeValidHostName(routeId);

        When(match => !string.IsNullOrWhiteSpace(match.Path), () =>
            RuleFor(match => match.Path)
                .MaximumLength(RouteMatchConstants.PathMaxLength)
                .WithMessage($"Path must be at most {RouteMatchConstants.PathMaxLength} characters long.")
                .MustBeValidRoutePath(routeId)
                .Must(path => path!.StartsWith('/'))
                .WithMessage("Path must start with '/'.")
        );

        RuleForEach(match => match.Headers)
          .SetValidator(new RouteHeaderValidator())
          .When(match => match.Headers is not null);

        RuleFor(match => match.Headers)
          .Must(HaveUniqueHeaderNames)
          .When(match => match.Headers is not null)
          .WithMessage($"Header names must be unique (case-insensitive) for route '{routeId}'.");

        RuleForEach(match => match.QueryParameters)
          .SetValidator(new RouteQueryParameterValidator(routeId))
          .When(match => match.QueryParameters is not null);

        RuleFor(match => match.QueryParameters)
          .Must(HaveUniqueQueryParameterNames)
          .When(match => match.QueryParameters is not null)
          .WithMessage($"Query parameter names must be unique (case-insensitive) for route '{routeId}'.");
    }

    private static bool HaveUniqueHeaderNames(RouteHeaderBaseContract[]? headers) =>
        headers is null
        || headers.Select(header => header.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == headers.Length;

    private static bool HaveUniqueQueryParameterNames(RouteQueryParameterBaseContract[]? parameters) =>
        parameters is null
        || parameters.Select(parameter => parameter.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() == parameters.Length;
}
