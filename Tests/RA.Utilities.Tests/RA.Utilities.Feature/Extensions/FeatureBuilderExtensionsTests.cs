using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Builders;
using RA.Utilities.Feature.Extensions;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Extensions;

/// <summary>
/// Contains tests for <see cref="FeatureBuilderExtensions"/>.
/// </summary>
public class FeatureBuilderExtensionsTests
{
    /// <summary>
    /// Verifies that adding a request-response feature registers the handler as scoped and
    /// returns a response feature builder over the same service collection.
    /// </summary>
    [Fact]
    public void AddFeature_WithResponse_ShouldRegisterScopedHandlerAndReturnBuilder()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        FeatureBuilder<AddFeatureRequest, string> builder =
            services.AddFeature<AddFeatureRequest, string, AddFeatureHandler>();

        // Assert
        builder.Services.Should().BeSameAs(services);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IRequestHandler<AddFeatureRequest, string>)
            && descriptor.ImplementationType == typeof(AddFeatureHandler)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
    }

    /// <summary>
    /// Verifies that adding a request-only feature registers the handler as scoped and
    /// returns a void feature builder over the same service collection.
    /// </summary>
    [Fact]
    public void AddFeature_WithoutResponse_ShouldRegisterScopedHandlerAndReturnBuilder()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        FeatureBuilder<AddFeatureVoidRequest> builder =
            services.AddFeature<AddFeatureVoidRequest, AddFeatureVoidHandler>();

        // Assert
        builder.Services.Should().BeSameAs(services);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IRequestHandler<AddFeatureVoidRequest>)
            && descriptor.ImplementationType == typeof(AddFeatureVoidHandler)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
    }

    /// <summary>
    /// Verifies that adding a notification feature returns a notification builder over the
    /// same service collection.
    /// </summary>
    [Fact]
    public void AddNotification_ShouldReturnNotificationBuilder()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        NotificationFeatureBuilder<AddFeatureNotification> builder =
            services.AddNotification<AddFeatureNotification>();

        // Assert
        builder.Services.Should().BeSameAs(services);
        services.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that a feature configured through the builder extensions is dispatched by the mediator.
    /// </summary>
    [Fact]
    public async Task AddFeature_ShouldEnableDispatchThroughMediator()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMediator();
        services.AddFeature<AddFeatureRequest, string, AddFeatureHandler>();
        using ServiceProvider provider = services.BuildServiceProvider();
        IMediator mediator = provider.GetRequiredService<IMediator>();

        // Act
        string result = await mediator.Send<AddFeatureRequest, string>(new AddFeatureRequest("x"));

        // Assert
        result.Should().Be("handled:x");
    }
}

/// <summary>
/// A request with a response used by the feature builder extension tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record AddFeatureRequest(string Value) : IRequest<string>;

/// <summary>
/// A request without a response used by the feature builder extension tests.
/// </summary>
public sealed record AddFeatureVoidRequest : IRequest;

/// <summary>
/// A notification used by the feature builder extension tests.
/// </summary>
public sealed record AddFeatureNotification : INotification;

/// <summary>
/// A request handler used by the feature builder extension tests.
/// </summary>
public sealed class AddFeatureHandler : IRequestHandler<AddFeatureRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(AddFeatureRequest request, CancellationToken cancellationToken) =>
        Task.FromResult($"handled:{request.Value}");
}

/// <summary>
/// A request handler used by the feature builder extension tests.
/// </summary>
public sealed class AddFeatureVoidHandler : IRequestHandler<AddFeatureVoidRequest>
{
    /// <inheritdoc/>
    public Task HandleAsync(AddFeatureVoidRequest request, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
