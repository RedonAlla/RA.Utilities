using System;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Common;

internal static class UriConstraints
{
    public static bool IsAbsoluteHttpUri(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
