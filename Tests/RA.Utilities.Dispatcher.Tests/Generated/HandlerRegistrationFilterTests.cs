using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Core.Results;
using RA.Utilities.Dispatcher.Abstractions;
using RA.Utilities.Dispatcher.Generated;
using RA.Utilities.Dispatcher.Models;
using RA.Utilities.Dispatcher.Options;

namespace RA.Utilities.Dispatcher.Tests;

/// <summary>
/// Drives <see cref="HandlerRegistrationFilter"/> directly to cover the descriptor shapes the
/// generated registrations never produce: factory registrations, unrelated service types, and
/// behaviors whose message has no handler at all.
/// </summary>
public class HandlerRegistrationFilterTests
{
    [Fact]
    public void Apply_WithFactoryRegistration_KeepsDescriptorWithoutImplementationType()
    {
        var services = new ServiceCollection();
        services.AddScoped<IRequestHandler<FilteredRequest, string>, FilteredRequestHandler>();
        services.AddSingleton<IPipelineBehavior<FilteredRequest, string>>(static _ => new FilteredFactoryBehavior());

        HandlerRegistrationFilter.Apply(
            services,
            0,
            new DispatcherOptions { ExcludeHandlers = [typeof(FilteredRequestHandler)] });

        services.Should().NotContain(static descriptor => descriptor.ServiceType == typeof(IRequestHandler<FilteredRequest, string>));
        services.Should().ContainSingle(static descriptor => descriptor.ServiceType == typeof(IPipelineBehavior<FilteredRequest, string>));
    }

    [Fact]
    public void Apply_WithUnrelatedServiceType_KeepsDescriptor()
    {
        var services = new ServiceCollection();
        services.AddScoped<IRequestHandler<FilteredRequest, string>, FilteredRequestHandler>();
        services.AddSingleton<FilteredService>();

        HandlerRegistrationFilter.Apply(services, 0, new DispatcherOptions { ExcludeHandlers = [] });

        services.Should().ContainSingle(static descriptor => descriptor.ServiceType == typeof(FilteredService));
    }

    [Fact]
    public void Apply_WithHandlerImplementingSeveralMessages_MapsEachMessage()
    {
        var services = new ServiceCollection();
        services.AddScoped<IRequestHandler<FilteredRequestA, string>, MultiMessageHandler>();
        services.AddScoped<IRequestHandler<FilteredRequestB, string>, MultiMessageHandler>();

        HandlerRegistrationFilter.Apply(services, 0, new DispatcherOptions { ExcludeHandlers = [] });

        services.Should().HaveCount(2);
    }

    [Fact]
    public void Apply_WithGenericUnrelatedServiceType_KeepsDescriptor()
    {
        var services = new ServiceCollection();
        services.AddTransient<IEnumerable<FilteredService>, List<FilteredService>>();

        HandlerRegistrationFilter.Apply(services, 0, new DispatcherOptions { ExcludeHandlers = [] });

        services.Should().ContainSingle(static descriptor => descriptor.ServiceType == typeof(IEnumerable<FilteredService>));
    }

    [Fact]
    public void Apply_WhenBehaviorMessageHasNoHandler_KeepsBehavior()
    {
        var services = new ServiceCollection();
        services.AddTransient<IPipelineBehavior<OrphanFilterRequest, string>, OrphanFilterBehavior>();

        HandlerRegistrationFilter.Apply(services, 0, new DispatcherOptions { ExcludeHandlers = [] });

        services.Should().ContainSingle(static descriptor => descriptor.ServiceType == typeof(IPipelineBehavior<OrphanFilterRequest, string>));
    }
}

public record FilteredRequest : IRequest<string>;

public class FilteredRequestHandler : IRequestHandler<FilteredRequest, string>
{
    public ValueTask<Result<string>> HandleAsync(FilteredRequest request, CancellationToken cancellationToken) =>
        ValueTask.FromResult(Result.Success("ok"));
}

public class FilteredFactoryBehavior : IPipelineBehavior<FilteredRequest, string>
{
    public ValueTask<Result<string>> HandleAsync(
        FilteredRequest request, RequestHandlerDelegate<string> next, CancellationToken cancellationToken) =>
        next();
}

public sealed class FilteredService;

public record FilteredRequestA : IRequest<string>;

public record FilteredRequestB : IRequest<string>;

public class MultiMessageHandler :
    IRequestHandler<FilteredRequestA, string>,
    IRequestHandler<FilteredRequestB, string>
{
    public ValueTask<Result<string>> HandleAsync(FilteredRequestA request, CancellationToken cancellationToken) =>
        ValueTask.FromResult(Result.Success("a"));

    public ValueTask<Result<string>> HandleAsync(FilteredRequestB request, CancellationToken cancellationToken) =>
        ValueTask.FromResult(Result.Success("b"));
}

// The missing handler is the point of the test: the filter must keep a behavior whose
// message has no handler at all.
#pragma warning disable DSAG007
public record OrphanFilterRequest : IRequest<string>;
#pragma warning restore DSAG007

public class OrphanFilterBehavior : IPipelineBehavior<OrphanFilterRequest, string>
{
    public ValueTask<Result<string>> HandleAsync(
        OrphanFilterRequest request, RequestHandlerDelegate<string> next, CancellationToken cancellationToken) =>
        next();
}
