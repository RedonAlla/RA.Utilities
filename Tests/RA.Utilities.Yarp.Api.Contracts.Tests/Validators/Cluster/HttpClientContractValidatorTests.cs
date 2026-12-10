using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="HttpClientContractValidator"/>.
/// </summary>
public sealed class HttpClientContractValidatorTests
{
    [Fact]
    public void Defaults_ShouldPass()
    {
        new HttpClientContractValidator()
            .TestValidate(new HttpClientBaseContract())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ValidSettings_ShouldPass()
    {
        var contract = new HttpClientBaseContract
        {
            MaxConnectionsPerServer = 10,
            RequestHeaderEncoding = "utf-8",
            ResponseHeaderEncoding = "utf-8",
            WebProxy = new() { Address = "http://proxy.internal:8080" },
        };

        new HttpClientContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MaxConnectionsPerServer_ShouldBePositive()
    {
        var contract = new HttpClientBaseContract { MaxConnectionsPerServer = 0 };

        new HttpClientContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.MaxConnectionsPerServer);
    }

    [Fact]
    public void RequestHeaderEncoding_ShouldRejectUnknownEncoding()
    {
        var contract = new HttpClientBaseContract { RequestHeaderEncoding = "no-such-encoding" };

        new HttpClientContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.RequestHeaderEncoding);
    }

    [Fact]
    public void ResponseHeaderEncoding_ShouldRejectUnknownEncoding()
    {
        var contract = new HttpClientBaseContract { ResponseHeaderEncoding = "no-such-encoding" };

        new HttpClientContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(c => c.ResponseHeaderEncoding);
    }

    [Fact]
    public void WebProxyAddress_ShouldRequireAbsoluteHttpUri()
    {
        var contract = new HttpClientBaseContract
        {
            WebProxy = new() { Address = "proxy.internal:8080" },
        };

        new HttpClientContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor("WebProxy.Address");
    }
}
