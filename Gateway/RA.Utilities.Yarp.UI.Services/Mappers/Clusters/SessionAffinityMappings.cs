using System;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class SessionAffinityMappings
{
    public static SessionAffinityEntity ToEntity(SessionAffinityBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        Enabled = request.Enabled,
        Policy = request.Policy,
        FailurePolicy = request.FailurePolicy,
        AffinityKeyName = request.AffinityKeyName,
        Cookie = request.Cookie is null ? null : ToCookie(request.Cookie),
    };

    public static SessionAffinityCookieEntity ToCookie(SessionAffinityCookieBaseContract request) => new()
    {
        Path = request.Path,
        Domain = request.Domain,
        HttpOnly = request.HttpOnly,
        SecurePolicy = request.SecurePolicy,
        SameSite = request.SameSite,
        Expiration = request.Expiration,
        MaxAge = request.MaxAge,
        IsEssential = request.IsEssential,
    };

    public static SessionAffinityBaseContract ToContract(SessionAffinityEntity affinity) => new()
    {
        Enabled = affinity.Enabled,
        Policy = affinity.Policy,
        FailurePolicy = affinity.FailurePolicy,
        AffinityKeyName = affinity.AffinityKeyName,
        Cookie = affinity.Cookie is null ? null : ToCookie(affinity.Cookie),
    };

    private static SessionAffinityCookieBaseContract ToCookie(SessionAffinityCookieEntity cookie) => new()
    {
        Path = cookie.Path,
        Domain = cookie.Domain,
        HttpOnly = cookie.HttpOnly,
        SecurePolicy = cookie.SecurePolicy,
        SameSite = cookie.SameSite,
        Expiration = cookie.Expiration,
        MaxAge = cookie.MaxAge,
        IsEssential = cookie.IsEssential,
    };

    public static SessionAffinityEntity ToEntity(SessionAffinityBaseContract request, SessionAffinityEntity affinity)
    {
        affinity.Enabled = request.Enabled;
        affinity.Policy = request.Policy;
        affinity.FailurePolicy = request.FailurePolicy;
        affinity.AffinityKeyName = request.AffinityKeyName;
        affinity.Cookie = request.Cookie is null ? null : SessionAffinityMappings.ToCookie(request.Cookie);

        return affinity;
    }
}