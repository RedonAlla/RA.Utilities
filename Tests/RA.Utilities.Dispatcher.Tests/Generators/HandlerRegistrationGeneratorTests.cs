using System;
using System.Linq;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using RA.Utilities.Dispatcher.Tests.Generators;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for <see cref="global::RA.Utilities.Dispatcher.Generators.HandlerRegistrationGenerator"/>:
/// the generated registration initializer, its ordering, and the per-type diagnostics.
/// </summary>
public class HandlerRegistrationGeneratorTests
{
    private const string FullScenario = """
        using System.Threading;
        using System.Threading.Tasks;
        using RA.Utilities.Core.Results;
        using RA.Utilities.Dispatcher.Abstractions;
        using RA.Utilities.Dispatcher.Models;

        namespace TestApp
        {
            public sealed record Ping(string Value) : IRequest<Pong>;

            public sealed record Pong(string Value);

            public sealed class PingHandler : IRequestHandler<Ping, Pong>
            {
                public ValueTask<Result<Pong>> HandleAsync(Ping request, CancellationToken cancellationToken)
                    => ValueTask.FromResult(Result.Success(new Pong(request.Value)));
            }

            public sealed record DoNothing : IRequest;

            public sealed class DoNothingHandler : IRequestHandler<DoNothing>
            {
                public ValueTask<Result> HandleAsync(DoNothing request, CancellationToken cancellationToken)
                    => ValueTask.FromResult(Result.Success());
            }

            public sealed record OrderPlaced(string OrderId) : INotification;

            public sealed class OrderPlacedHandler : INotificationHandler<OrderPlaced>
            {
                public ValueTask<Result> HandleAsync(OrderPlaced notification, CancellationToken cancellationToken)
                    => ValueTask.FromResult(Result.Success());
            }

            public sealed class PingBehavior : IPipelineBehavior<Ping, Pong>
            {
                public ValueTask<Result<Pong>> HandleAsync(Ping request, RequestHandlerDelegate<Pong> next, CancellationToken cancellationToken)
                    => next();
            }
        }
        """;

    [Fact]
    public void Generate_WithHandlersAndBehaviors_EmitsRegistrationsAndCompiles()
    {
        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([FullScenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(
            runResult,
            DispatcherGeneratorTestHost.HandlerRegistrationsHintName)!;
        source.Should().Contain("internal static class HandlerRegistrationInitializer");
        source.Should().Contain("global::RA.Utilities.Dispatcher.Generated.HandlerRegistrations.Add(static services =>");

        source.Should().Contain(
            "AddScoped<global::RA.Utilities.Dispatcher.Abstractions.IRequestHandler<global::TestApp.Ping, global::TestApp.Pong>, global::TestApp.PingHandler>(services);");
        source.Should().Contain("AddScoped<global::TestApp.PingHandler>(services);");
        source.Should().Contain(
            "AddScoped<global::RA.Utilities.Dispatcher.Abstractions.IRequestHandler<global::TestApp.DoNothing>, global::TestApp.DoNothingHandler>(services);");
        source.Should().Contain(
            "AddTransient<global::RA.Utilities.Dispatcher.Abstractions.INotificationHandler<global::TestApp.OrderPlaced>, global::TestApp.OrderPlacedHandler>(services);");
        source.Should().Contain("AddTransient<global::TestApp.OrderPlacedHandler>(services);");
        source.Should().Contain(
            "AddTransient<global::RA.Utilities.Dispatcher.Abstractions.IPipelineBehavior<global::TestApp.Ping, global::TestApp.Pong>, global::TestApp.PingBehavior>(services);");
        source.Should().NotContain("AddTransient<global::TestApp.PingBehavior>(services);");

        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithoutHandlers_EmitsNothing()
    {
        // Arrange
        const string Scenario = """
            namespace TestApp
            {
                public class Base
                {
                }

                public sealed class Derived : Base
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WhenInitializerDisabled_EmitsNothing()
    {
        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator(
            [FullScenario],
            DispatcherGeneratorTestHost.InitializerDisabledParseOptions);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithoutRuntimeContracts_EmitsNothing()
    {
        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator(
            [FullScenario],
            includeRuntime: false);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithStructHandler_ReportsDsag004()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public struct StructHandler : IRequestHandler<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }

                public sealed class PlainRequest : IRequest<int>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be("DSAG004");
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Generate_WithGenericHandlerAndBehavior_ReportsDsag002AndDsag010()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;
            using RA.Utilities.Dispatcher.Models;

            namespace TestApp
            {
                public sealed class PlainRequest : IRequest<int>
                {
                }

                public sealed class GenericHandler<T> : IRequestHandler<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }

                public sealed class GenericBehavior<T> : IPipelineBehavior<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, RequestHandlerDelegate<int> next, CancellationToken cancellationToken)
                        => next();
                }
            }

            namespace Other
            {
                using TestApp;

                public sealed class GenericHandler<T> : IRequestHandler<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics
            .Select(static diagnostic => diagnostic.Id)
            .OrderBy(static id => id, StringComparer.Ordinal)
            .Should().Equal("DSAG002", "DSAG010");
    }

    [Fact]
    public void Generate_WithInaccessibleHandler_ReportsDsag003()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public static class Holder
                {
                    private sealed class HiddenHandler : IRequestHandler<PlainRequest, int>
                    {
                        public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                            => ValueTask.FromResult(Result.Success(0));
                    }
                }

                public sealed class PlainRequest : IRequest<int>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be("DSAG003");
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Generate_WithDuplicateRequestHandlers_ReportsDsag005()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class PlainRequest : IRequest<int>
                {
                }

                public sealed class FirstHandler : IRequestHandler<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(1));
                }

                public sealed class SecondHandler : IRequestHandler<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(2));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        // Both registrations are emitted, but one of them is reported as a duplicate.
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().ContainSingle();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG005").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        diagnostic.GetMessage().Should().Contain("SecondHandler");
    }

    [Fact]
    public void Generate_WithHandlerImplementingSeveralContracts_RegistersSelfOnce()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class PlainRequest : IRequest<int>
                {
                }

                public sealed record Happened : INotification;

                public sealed class DualHandler : IRequestHandler<PlainRequest, int>, INotificationHandler<Happened>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(1));

                    public ValueTask<Result> HandleAsync(Happened notification, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(
            runResult,
            DispatcherGeneratorTestHost.HandlerRegistrationsHintName)!;
        source.Should().Contain(
            "AddScoped<global::RA.Utilities.Dispatcher.Abstractions.IRequestHandler<global::TestApp.PlainRequest, int>, global::TestApp.DualHandler>(services);");
        source.Should().Contain(
            "AddTransient<global::RA.Utilities.Dispatcher.Abstractions.INotificationHandler<global::TestApp.Happened>, global::TestApp.DualHandler>(services);");

        // The concrete type is registered as itself once, regardless of how many contracts it implements.
        int selfRegistrations =
            CountOccurrences(source, "AddScoped<global::TestApp.DualHandler>(services);")
            + CountOccurrences(source, "AddTransient<global::TestApp.DualHandler>(services);");
        selfRegistrations.Should().Be(1);
    }

    [Fact]
    public void Generate_WithVoidAndNotificationBehaviors_RegistersThemUnderInterfaces()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;
            using RA.Utilities.Dispatcher.Models;

            namespace TestApp
            {
                public sealed record VoidRequest : IRequest;

                public sealed class VoidBehavior : IPipelineBehavior<VoidRequest>
                {
                    public ValueTask<Result> HandleAsync(VoidRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken)
                        => next();
                }

                public sealed record Happened : INotification;

                public sealed class NotifyBehavior : INotificationBehavior<Happened>
                {
                    public ValueTask<Result> HandleAsync(Happened notification, NotificationHandlerDelegate next, CancellationToken cancellationToken)
                        => next();
                }
            }
            """;

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(
            runResult,
            DispatcherGeneratorTestHost.HandlerRegistrationsHintName)!;
        source.Should().Contain(
            "AddTransient<global::RA.Utilities.Dispatcher.Abstractions.IPipelineBehavior<global::TestApp.VoidRequest>, global::TestApp.VoidBehavior>(services);");
        source.Should().Contain(
            "AddTransient<global::RA.Utilities.Dispatcher.Abstractions.INotificationBehavior<global::TestApp.Happened>, global::TestApp.NotifyBehavior>(services);");
        source.Should().NotContain("AddTransient<global::TestApp.VoidBehavior>(services);");
        source.Should().NotContain("AddTransient<global::TestApp.NotifyBehavior>(services);");
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithOrderedBehaviors_RegistersThemInOrder()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;
            using RA.Utilities.Dispatcher.Attributes;
            using RA.Utilities.Dispatcher.Models;

            namespace TestApp
            {
                public sealed class PlainRequest : IRequest<int>
                {
                }

                [PipelineBehaviorOrder(5)]
                public sealed class LateBehavior : IPipelineBehavior<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, RequestHandlerDelegate<int> next, CancellationToken cancellationToken)
                        => next();
                }

                [PipelineBehaviorOrder(1)]
                public sealed class EarlyBehavior : IPipelineBehavior<PlainRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(PlainRequest request, RequestHandlerDelegate<int> next, CancellationToken cancellationToken)
                        => next();
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(
            runResult,
            DispatcherGeneratorTestHost.HandlerRegistrationsHintName)!;
        int earlyIndex = source.IndexOf("global::TestApp.EarlyBehavior>(services);", StringComparison.Ordinal);
        int lateIndex = source.IndexOf("global::TestApp.LateBehavior>(services);", StringComparison.Ordinal);
        earlyIndex.Should().BeGreaterThan(0);
        lateIndex.Should().BeGreaterThan(0);
        earlyIndex.Should().BeLessThan(lateIndex);
    }

    [Fact]
    public void Generate_WhenModuleInitializerAttributeIsUnavailable_ReportsDsag001AndEmitsNothing()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class Ping : IRequest<string>
                {
                }

                public sealed class PingHandler : IRequestHandler<Ping, string>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunHandlerRegistrationGeneratorWithoutModuleInitializer([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG001").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
        diagnostic.Location.Kind.Should().Be(LocationKind.None);
    }

    [Fact]
    public void Generate_WhenCompilationIsVisualBasic_EmitsNothingAndReportsNothing()
    {
        // Arrange: a VB project that references the package runs the generator with
        // VisualBasicParseOptions, so the C#-only preprocessor seam must be treated as inactive.
        const string Scenario = """
            Public Class Marker
            End Class
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunGeneratorWithVisualBasic(
            new global::RA.Utilities.Dispatcher.Generators.HandlerRegistrationGenerator(),
            [Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    private static int CountOccurrences(string source, string value)
    {
        int count = 0;
        int index = source.IndexOf(value, StringComparison.Ordinal);

        while (index >= 0)
        {
            count++;
            index = source.IndexOf(value, index + value.Length, StringComparison.Ordinal);
        }

        return count;
    }
}
