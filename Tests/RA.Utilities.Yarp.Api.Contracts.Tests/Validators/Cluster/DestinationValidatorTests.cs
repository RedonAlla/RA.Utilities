using System;
using System.Collections.Generic;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="DestinationValidator"/>.
/// </summary>
public sealed class DestinationValidatorTests
{
    [Fact]
    public async Task UniqueName_ShouldPass()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-b",
            Address = "https://orders-b.example.com/",
        };

        TestValidationResult<DestinationBaseContract> result =
            await CreateValidator("orders-a").TestValidateAsync(destination);

        result.ShouldNotHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public async Task DuplicateName_ShouldFail()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.example.com/",
        };

        TestValidationResult<DestinationBaseContract> result =
            await CreateValidator("orders-a").TestValidateAsync(destination);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public async Task InvalidAddress_ShouldStillFail()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-b",
            Address = "not-a-uri",
        };

        TestValidationResult<DestinationBaseContract> result =
            await CreateValidator().TestValidateAsync(destination);

        result.ShouldHaveValidationErrorFor(x => x.Address);
    }

    private static DestinationValidator CreateValidator(params string[] existingNames) =>
        new(new HashSet<string>(existingNames, StringComparer.Ordinal));
}
