using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Behaviors;
using RA.Utilities.Feature.Builders;
using RA.Utilities.Feature.Models;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Builders;

/// <summary>
/// Contains tests for <see cref="FeatureBuilder{TRequest}"/> and
/// <see cref="FeatureBuilder{TRequest, TResponse}"/>.
/// </summary>
public class FeatureBuilderTests
{
    /// <summary>
    /// Verifies that the response builder exposes the service collection and registers
    /// a decoration as a transient pipeline behavior.
    /// </summary>
    [Fact]
    public void ResponseBuilder_AddDecoration_ShouldRegisterTransientBehavior()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = new FeatureBuilder<BuilderRequest, string>(services);

        // Act
        FeatureBuilder<BuilderRequest, string> result = builder.AddDecoration<BuilderResponseBehavior>();

        // Assert
        result.Should().BeSameAs(builder);
        builder.Services.Should().BeSameAs(services);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IPipelineBehavior<BuilderRequest, string>)
            && descriptor.ImplementationType == typeof(BuilderResponseBehavior)
            && descriptor.Lifetime == ServiceLifetime.Transient);
    }

    /// <summary>
    /// Verifies that the response builder's validator registration also wires the validation behavior.
    /// </summary>
    [Fact]
    public void ResponseBuilder_AddValidator_ShouldRegisterValidatorAndValidationBehavior()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = new FeatureBuilder<BuilderRequest, string>(services);

        // Act
        FeatureBuilder<BuilderRequest, string> result = builder.AddValidator<BuilderResponseValidator>();

        // Assert
        result.Should().BeSameAs(builder);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IValidator<BuilderRequest>)
            && descriptor.ImplementationType == typeof(BuilderResponseValidator)
            && descriptor.Lifetime == ServiceLifetime.Transient);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IPipelineBehavior<BuilderRequest, string>)
            && descriptor.ImplementationType == typeof(ValidationBehavior<BuilderRequest, string>)
            && descriptor.Lifetime == ServiceLifetime.Transient);
    }

    /// <summary>
    /// Verifies that the void builder registers a decoration as a transient pipeline behavior.
    /// </summary>
    [Fact]
    public void VoidBuilder_AddDecoration_ShouldRegisterTransientBehavior()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = new FeatureBuilder<BuilderVoidRequest>(services);

        // Act
        FeatureBuilder<BuilderVoidRequest> result = builder.AddDecoration<BuilderVoidBehavior>();

        // Assert
        result.Should().BeSameAs(builder);
        builder.Services.Should().BeSameAs(services);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IPipelineBehavior<BuilderVoidRequest>)
            && descriptor.ImplementationType == typeof(BuilderVoidBehavior)
            && descriptor.Lifetime == ServiceLifetime.Transient);
    }

    /// <summary>
    /// Verifies that the void builder's validator registration also wires the validation behavior.
    /// </summary>
    [Fact]
    public void VoidBuilder_AddValidator_ShouldRegisterValidatorAndValidationBehavior()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = new FeatureBuilder<BuilderVoidRequest>(services);

        // Act
        FeatureBuilder<BuilderVoidRequest> result = builder.AddValidator<BuilderVoidValidator>();

        // Assert
        result.Should().BeSameAs(builder);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IValidator<BuilderVoidRequest>)
            && descriptor.ImplementationType == typeof(BuilderVoidValidator)
            && descriptor.Lifetime == ServiceLifetime.Transient);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(IPipelineBehavior<BuilderVoidRequest>)
            && descriptor.ImplementationType == typeof(ValidationBehavior<BuilderVoidRequest>)
            && descriptor.Lifetime == ServiceLifetime.Transient);
    }

    /// <summary>
    /// Verifies that the notification builder registers handlers and decorations as transient services.
    /// </summary>
    [Fact]
    public void NotificationBuilder_ShouldRegisterHandlerAndDecoration()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = new NotificationFeatureBuilder<BuilderNotification>(services);

        // Act
        NotificationFeatureBuilder<BuilderNotification> withHandler = builder.AddHandler<BuilderNotificationHandler>();
        NotificationFeatureBuilder<BuilderNotification> withDecoration = builder.AddDecoration<BuilderNotificationBehavior>();

        // Assert
        withHandler.Should().BeSameAs(builder);
        withDecoration.Should().BeSameAs(builder);
        builder.Services.Should().BeSameAs(services);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(INotificationHandler<BuilderNotification>)
            && descriptor.ImplementationType == typeof(BuilderNotificationHandler)
            && descriptor.Lifetime == ServiceLifetime.Transient);
        services.Should().ContainSingle(descriptor =>
            descriptor.ServiceType == typeof(INotificationBehavior<BuilderNotification>)
            && descriptor.ImplementationType == typeof(BuilderNotificationBehavior)
            && descriptor.Lifetime == ServiceLifetime.Transient);
    }
}

/// <summary>
/// A request with a response used by the feature builder tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record BuilderRequest(string Value) : IRequest<string>;

/// <summary>
/// A request without a response used by the feature builder tests.
/// </summary>
public sealed record BuilderVoidRequest : IRequest;

/// <summary>
/// A notification used by the feature builder tests.
/// </summary>
public sealed record BuilderNotification : INotification;

/// <summary>
/// A handler used by the feature builder tests.
/// </summary>
public sealed class BuilderRequestHandler : IRequestHandler<BuilderRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(BuilderRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(request.Value);
}

/// <summary>
/// A handler used by the feature builder tests.
/// </summary>
public sealed class BuilderVoidRequestHandler : IRequestHandler<BuilderVoidRequest>
{
    /// <inheritdoc/>
    public Task HandleAsync(BuilderVoidRequest request, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}

/// <summary>
/// A pipeline behavior used by the feature builder tests.
/// </summary>
public sealed class BuilderResponseBehavior : IPipelineBehavior<BuilderRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(BuilderRequest request, RequestHandlerDelegate<string> next, CancellationToken cancellationToken) =>
        next();
}

/// <summary>
/// A pipeline behavior used by the feature builder tests.
/// </summary>
public sealed class BuilderVoidBehavior : IPipelineBehavior<BuilderVoidRequest>
{
    /// <inheritdoc/>
    public Task HandleAsync(BuilderVoidRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken) =>
        next();
}

/// <summary>
/// A validator used by the feature builder tests.
/// </summary>
public sealed class BuilderResponseValidator : AbstractValidator<BuilderRequest>
{
}

/// <summary>
/// A validator used by the feature builder tests.
/// </summary>
public sealed class BuilderVoidValidator : AbstractValidator<BuilderVoidRequest>
{
}

/// <summary>
/// A notification handler used by the feature builder tests.
/// </summary>
public sealed class BuilderNotificationHandler : INotificationHandler<BuilderNotification>
{
    /// <inheritdoc/>
    public Task HandleAsync(BuilderNotification notification, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}

/// <summary>
/// A notification behavior used by the feature builder tests.
/// </summary>
public sealed class BuilderNotificationBehavior : INotificationBehavior<BuilderNotification>
{
    /// <inheritdoc/>
    public Task HandleAsync(BuilderNotification notification, NotificationHandlerDelegate next, CancellationToken cancellationToken) =>
        next();
}
