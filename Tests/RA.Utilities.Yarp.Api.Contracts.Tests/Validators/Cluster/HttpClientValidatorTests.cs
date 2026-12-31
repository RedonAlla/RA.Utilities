using FluentAssertions;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="HttpClientValidator{T}"/>.
/// </summary>
public sealed class HttpClientValidatorTests
{
    [Fact]
    public void Defaults_ShouldPass()
    {
        CreateValidator().TestValidate(new HttpClientBaseContract()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ResponseHeaderEncoding_ShouldRejectUnknownEncoding()
    {
        var contract = new HttpClientBaseContract { ResponseHeaderEncoding = "no-such-encoding" };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.ResponseHeaderEncoding);
    }

    [Fact]
    public void ResponseHeaderEncoding_ShouldRejectValueLongerThanMaximum()
    {
        var contract = new HttpClientBaseContract { ResponseHeaderEncoding = new string('a', 101) };

        TestValidationResult<HttpClientBaseContract> result = CreateValidator().TestValidate(contract);

        result.Errors.Should().Contain(error =>
            error.ErrorMessage == "ResponseHeaderEncoding must be at most 100 characters long.");
    }

    [Fact]
    public void RequestHeaderEncoding_ShouldRejectUnknownEncoding()
    {
        var contract = new HttpClientBaseContract { RequestHeaderEncoding = "no-such-encoding" };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.RequestHeaderEncoding);
    }

    [Fact]
    public void KnownEncodings_ShouldPass()
    {
        var contract = new HttpClientBaseContract
        {
            RequestHeaderEncoding = "utf-8",
            ResponseHeaderEncoding = "iso-8859-1",
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MaxConnectionsPerServer_ShouldBePositive()
    {
        var contract = new HttpClientBaseContract { MaxConnectionsPerServer = -1 };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.MaxConnectionsPerServer);
    }

    [Fact]
    public void WebProxyAddress_ShouldRequireAbsoluteHttpUri()
    {
        var contract = new HttpClientBaseContract
        {
            WebProxy = new() { Address = "not-a-uri" },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("WebProxy.Address");
    }

    private static HttpClientValidator<HttpClientBaseContract> CreateValidator() => new("cluster-1");
}
