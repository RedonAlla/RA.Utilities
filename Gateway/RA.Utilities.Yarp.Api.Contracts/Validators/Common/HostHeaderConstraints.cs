using System;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Common;

internal static class HostHeaderConstraints
{
    public static bool IsHostHeader(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && !ContainsForbiddenCharacter(value)
        && Uri.TryCreate($"{Uri.UriSchemeHttp}://{value}", UriKind.Absolute, out Uri? uri)
        && uri.Host.Length > 0;

    private static bool ContainsForbiddenCharacter(string value)
    {
        foreach (char character in value)
        {
            if (char.IsWhiteSpace(character) || character is '/' or '?' or '#' or '@' or '\\' or '*')
                return true;
        }

        return false;
    }
}
