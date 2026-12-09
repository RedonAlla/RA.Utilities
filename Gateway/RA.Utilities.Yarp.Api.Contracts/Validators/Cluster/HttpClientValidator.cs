using System;
using System.Text;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Api.Contracts.Validators.Common;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class HttpClientValidator<T> : AbstractValidator<T> where T : HttpClientBaseContract
{
    public HttpClientValidator(string clusterId)
    {
        When(c => !string.IsNullOrEmpty(c.RequestHeaderEncoding), () =>
            RuleFor(c => c.RequestHeaderEncoding)
                .MaximumLength(HttpClientConstants.RequestHeaderEncodingMaxLength)
                .WithMessage($"RequestHeaderEncoding must be at most {HttpClientConstants.RequestHeaderEncodingMaxLength} characters long.")
                .Must(BeValidEncoding)
                .WithMessage((_, encoding) =>
                    $"Invalid request header encoding '{encoding}' set on the cluster '{clusterId}'. " +
                    "Use a name accepted by Encoding.GetEncoding, such as 'utf-8' or 'iso-8859-1'."
                )
        );

        When(c => !string.IsNullOrEmpty(c.ResponseHeaderEncoding), () =>
            RuleFor(c => c.ResponseHeaderEncoding)
                .MaximumLength(HttpClientConstants.ResponseHeaderEncodingMaxLength)
                .WithMessage($"ResponseHeaderEncoding must be at most {HttpClientConstants.RequestHeaderEncodingMaxLength} characters long.")
                .Must(BeValidEncoding)
                .WithMessage((_, encoding) =>
                    $"Invalid response header encoding '{encoding}' set on the cluster '{clusterId}'. " +
                    "Use a name accepted by Encoding.GetEncoding, such as 'utf-8' or 'iso-8859-1'."
                )
        );

        RuleFor(c => c.MaxConnectionsPerServer)
            .Must(c => c is null || c > 0)
            .WithMessage($"Max connections per server limit set on the cluster '{clusterId}' must be positive.");

        When(c => c.WebProxy is not null, () =>
            RuleFor(c => c.WebProxy!.Address)
                .MaximumLength(WebProxyConstants.AddressMaxLength)
                .WithMessage($"Address must be at most {WebProxyConstants.AddressMaxLength} characters long.")
                .Must(UriConstraints.IsAbsoluteHttpUri)
                .WithMessage("Address must be an absolute http(s) URI.")
        );
    }

    private static bool BeValidEncoding(string? name)
    {
        try
        {
            Encoding.GetEncoding(name!);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
