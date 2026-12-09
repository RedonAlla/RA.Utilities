using System;
using System.Net;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class ForwarderContractValidator<T> : AbstractValidator<T> where T : ForwarderRequestBaseContract
{
    private static readonly Version[] SupportedVersions =
    [
        HttpVersion.Version10,
        HttpVersion.Version11,
        HttpVersion.Version20,
        HttpVersion.Version30
    ];

    public ForwarderContractValidator()
    {
        RuleFor(r => r.Version)
            .Must(version => version is null || SupportedVersions.Contains(version))
            .WithMessage((_, version) =>
                $"Outgoing request version '{version}' is not any of supported HTTP versions (1.0, 1.1, 2 and 3)."
            );

        RuleFor(x => x.VersionPolicy).IsInEnum();
    }
}
