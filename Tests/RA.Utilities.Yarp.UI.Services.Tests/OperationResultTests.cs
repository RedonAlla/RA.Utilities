using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Yarp.UI.Services;

namespace RA.Utilities.Yarp.UI.Services.Tests;

public sealed class OperationResultTests
{
    [Fact]
    public void Success_HasNoError()
    {
        var result = Result.Success();

        result.Succeeded.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Fail_CarriesError()
    {
        var error = Error.NotFound("Route 'orders-api' was not found.");

        var result = Result.Fail(error);

        result.Succeeded.Should().BeFalse();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void GenericSuccess_CarriesValue()
    {
        var result = Result<string>.Success("orders-cluster");

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Be("orders-cluster");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void ErrorFactories_SetExpectedKindAndMessage()
    {
        Error.NotFound("missing").Should().Be(new Error(ErrorKind.NotFound, "missing"));
        Error.Conflict("conflict").Should().Be(new Error(ErrorKind.Conflict, "conflict"));
        Error.Invalid("invalid").Should().Be(new Error(ErrorKind.Invalid, "invalid"));

        Dictionary<string, string[]> errors = new() { ["Name"] = ["required"] };
        var validation = Error.Validation(errors);

        validation.Kind.Should().Be(ErrorKind.Validation);
        validation.Errors.Should().BeSameAs(errors);
    }
}
