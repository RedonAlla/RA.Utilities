using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Api.Contracts.Extensions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Extensions;

/// <summary>
/// Tests for <see cref="ServiceCollectionExtensions"/>.
/// </summary>
public sealed class ServiceCollectionExtensionsTests
{
    /// <summary>
    /// Verifies that <c>AddContractsValidator</c> registers every contract validator as scoped
    /// and returns the same service collection for fluent chaining.
    /// </summary>
    [Fact]
    public void AddContractsValidator_ShouldRegisterAllValidatorsAsScoped()
    {
        var services = new ServiceCollection();

        IServiceCollection result = services.AddContractsValidator();

        result.Should().BeSameAs(services);
        services.Should().HaveCount(16);
        services.Should().OnlyContain(descriptor =>
            descriptor.Lifetime == ServiceLifetime.Scoped
            && descriptor.ServiceType.IsGenericType
            && descriptor.ServiceType.GetGenericTypeDefinition() == typeof(IValidator<>));
    }
}
