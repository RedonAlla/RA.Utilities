using System.Collections.Immutable;
using System.Linq;
using System.Text;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RA.Utilities.Dispatcher.Tests.Generators;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for <see cref="global::RA.Utilities.Dispatcher.Generators.DispatcherImplementationGenerator"/>:
/// the generated mediator source, its diagnostics, and the fallback branches of the emission pipeline.
/// </summary>
public class DispatcherImplementationGeneratorTests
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
    public void Generate_WithMessagesAndHandlers_EmitsMonomorphicDispatchAndCompiles()
    {
        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([FullScenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("internal sealed class Dispatcher : global::RA.Utilities.Dispatcher.Abstractions.IDispatcher");
        source.Should().Contain("Send(global::TestApp.Ping request, global::System.Threading.CancellationToken cancellationToken = default)");
        source.Should().Contain("global::TestApp.PingHandler handler =");
        source.Should().Contain("Publish(global::TestApp.OrderPlaced notification");
        source.Should().Contain("Send(global::TestApp.DoNothing request");
        source.Should().Contain("IPipelineBehavior<global::TestApp.Ping, global::TestApp.Pong>");
        source.Should().Contain("DispatcherRegistrationInitializer");
        source.Should().Contain("if (requestType == typeof(global::TestApp.Ping))");

        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithReferenceMessage_EmitsNullCheckBeforeHandlerResolution()
    {
        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([FullScenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain(
            "Send(global::TestApp.Ping request, global::System.Threading.CancellationToken cancellationToken = default)\n        {\n            if (request is null)");
    }

    [Fact]
    public void Generate_WhenInitializerDisabled_DoesNotEmitModuleInitializer()
    {
        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [FullScenario],
            DispatcherGeneratorTestHost.InitializerDisabledParseOptions);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().NotContain("ModuleInitializer");
        source.Should().NotContain("DispatcherRegistrationInitializer");
    }

    [Fact]
    public void Generate_WithManyMessages_UsesDictionaryDispatch()
    {
        // Arrange
        var builder = new StringBuilder();
        builder.AppendLine("using RA.Utilities.Dispatcher.Abstractions;");
        builder.AppendLine("namespace Many");
        builder.AppendLine("{");

        for (int i = 0; i < 4; i++)
        {
            builder.AppendLine($"    public sealed record Response{i} : IRequest<int>;");
        }

        for (int i = 0; i < 3; i++)
        {
            builder.AppendLine($"    public sealed record Void{i} : IRequest;");
        }

        for (int i = 0; i < 2; i++)
        {
            builder.AppendLine($"    public sealed record Notification{i} : INotification;");
        }

        builder.AppendLine("}");
        string scenario = builder.ToString();

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("s_sendObject");
        source.Should().Contain("s_publish");
        source.Should().Contain("if (s_sendObject.TryGetValue(requestType");
        source.Should().NotContain("if (requestType == typeof");
        source.Should().NotContain("if (notificationType == typeof");
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithResponseMessagesOnly_EmitsResponseBoxAdapterOnly()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed record Query : IRequest<int>;

                public sealed class QueryHandler : IRequestHandler<Query, int>
                {
                    public ValueTask<Result<int>> HandleAsync(Query request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(1));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("BoxAsync");
        source.Should().NotContain("ToObjectResultAsync");
    }

    [Fact]
    public void Generate_WithVoidMessagesOnly_EmitsVoidAdapterOnly()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed record Command : IRequest;

                public sealed class CommandHandler : IRequestHandler<Command>
                {
                    public ValueTask<Result> HandleAsync(Command request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("ToObjectResultAsync");
        source.Should().NotContain("private static async global::System.Threading.Tasks.ValueTask<global::RA.Utilities.Core.Results.Result<object?>> BoxAsync");
    }

    [Fact]
    public void Generate_WithNotificationsOnly_EmitsNoResultAdapters()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed record Happened : INotification;

                public sealed class HappenedHandler : INotificationHandler<Happened>
                {
                    public ValueTask<Result> HandleAsync(Happened notification, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().NotContain("BoxAsync");
        source.Should().NotContain("ToObjectResultAsync");
        source.Should().NotContain("if (requestType == typeof");
    }

    [Fact]
    public void Generate_WithValueTypeMessage_OmitsNullCheck()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public struct CountRequest : IRequest<int>
                {
                    public int Amount { get; set; }
                }

                public sealed class CountRequestHandler : IRequestHandler<CountRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(CountRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Amount));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::TestApp.CountRequest request");
        source.Should().NotContain(
            "Send(global::TestApp.CountRequest request, global::System.Threading.CancellationToken cancellationToken = default)\n        {\n            if (request is null)");
    }

    [Fact]
    public void Generate_WithValueTypeVoidRequestAndNotification_OmitsNullChecks()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public struct StructCommand : IRequest
                {
                }

                public sealed class StructCommandHandler : IRequestHandler<StructCommand>
                {
                    public ValueTask<Result> HandleAsync(StructCommand request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }

                public struct StructEvent : INotification
                {
                }

                public sealed class StructEventHandler : INotificationHandler<StructEvent>
                {
                    public ValueTask<Result> HandleAsync(StructEvent notification, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }
            }
            """;

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::TestApp.StructCommand request");
        source.Should().Contain("Publish(global::TestApp.StructEvent notification");
        source.Should().NotContain(
            "Send(global::TestApp.StructCommand request, global::System.Threading.CancellationToken cancellationToken = default)\n        {\n            if (request is null)");
        source.Should().NotContain(
            "Send<TContext>(global::TestApp.StructCommand request, global::RA.Utilities.Dispatcher.Models.PipelineContext<TContext>? context = null, global::System.Threading.CancellationToken cancellationToken = default)\n            where TContext : class, new()\n        {\n            if (request is null)");
        source.Should().NotContain(
            "Publish(global::TestApp.StructEvent notification, global::System.Threading.CancellationToken cancellationToken = default)\n        {\n            if (notification is null)");
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithoutRuntimeContracts_EmitsNothing()
    {
        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [FullScenario],
            includeRuntime: false);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithInterfaceMessage_IgnoresIt()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public interface InterfaceRequest : IRequest<int>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithUnhandledRequest_ReportsDsag007()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed record Unhandled : IRequest<int>;
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG007").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
        diagnostic.Location.Should().NotBe(Location.None);
    }

    [Fact]
    public void Generate_WithAmbiguousMessage_ReportsDsag006()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class Ambiguous : IRequest<int>, IRequest<string>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG006").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
    }

    [Fact]
    public void Generate_WithNullableAnnotatedDuplicateResponses_CollapsesThemIntoOneResponse()
    {
        // Arrange
        const string Scenario = """
            #nullable enable
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class NullableDuplicate : IRequest<string>, IRequest<string?>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        // IRequest<string> and IRequest<string?> compare equal when nullability is ignored, so the
        // message still has a single response contract and must not be reported as ambiguous.
        runResult.Diagnostics.Should().NotContain(diagnostic => diagnostic.Id == "DSAG006");
        string? generated = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName);
        generated.Should().NotBeNull();
        generated.Should().Contain("NullableDuplicate");
    }

    [Fact]
    public void Generate_WithGenericAndInaccessibleMessages_ReportsDsag008()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class Generic<T> : IRequest<T>
                {
                }

                public class Holder
                {
                    private sealed class Hidden : IRequest<int>
                    {
                    }
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        var diagnostics = runResult.Diagnostics
            .Where(diagnostic => diagnostic.Id == "DSAG008")
            .ToImmutableArray();
        diagnostics.Should().HaveCount(2);
        diagnostics.Should().OnlyContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Warning);
    }

    [Fact]
    public void Generate_WithAbstractMessage_IgnoresIt()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public abstract class AbstractRequest : IRequest<int>
                {
                }

                public sealed class ConcreteRequest : AbstractRequest
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        // ConcreteRequest inherits the contract through the abstract class and is a declared
        // message itself; the abstract declaration must be skipped without any diagnostic.
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG007").Subject;
        diagnostic.GetMessage().Should().Contain("ConcreteRequest").And.NotContain("AbstractRequest");
    }

    [Fact]
    public void Generate_WithHandlerImplementingBothContracts_ReportsDsag009()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed record BothRequest(int Value) : IRequest<int>;

                public sealed class BothHandler : IRequestHandler<BothRequest>, IRequestHandler<BothRequest, int>
                {
                    ValueTask<Result> IRequestHandler<BothRequest>.HandleAsync(BothRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());

                    ValueTask<Result<int>> IRequestHandler<BothRequest, int>.HandleAsync(BothRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Value));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG009").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
        diagnostic.GetMessage().Should().Contain("BothHandler");
    }

    [Fact]
    public void Generate_WithReferencedAssemblyModels_EmitsDispatchForReferencedMessages()
    {
        // Arrange
        const string Library = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;
            using RA.Utilities.Dispatcher.Attributes;
            using RA.Utilities.Dispatcher.Models;

            namespace Lib
            {
                public sealed record LibRequest(int Value) : IRequest<int>;

                public sealed class LibRequestHandler : IRequestHandler<LibRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(LibRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Value));
                }

                public struct LibStructRequest : IRequest<int>
                {
                    public int Value { get; set; }
                }

                public sealed record LibNotification : INotification;

                public sealed class LibNotificationHandler : INotificationHandler<LibNotification>
                {
                    public ValueTask<Result> HandleAsync(LibNotification notification, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());
                }

                [PipelineBehaviorOrder(2)]
                public sealed class LibBehavior : IPipelineBehavior<LibRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(LibRequest request, RequestHandlerDelegate<int> next, CancellationToken cancellationToken)
                        => next();
                }

                [PipelineBehaviorOrder(3)]
                public sealed class LibNotificationBehavior : INotificationBehavior<LibNotification>
                {
                    public ValueTask<Result> HandleAsync(LibNotification notification, NotificationHandlerDelegate next, CancellationToken cancellationToken)
                        => next();
                }

                internal sealed class LibInternalRequest : IRequest<int>
                {
                }

                public abstract class LibAbstractRequest : IRequest<int>
                {
                }

                public sealed class LibGenericRequest<T> : IRequest<T>
                {
                }

                public static class LibContainer
                {
                    private sealed class LibHiddenRequest : IRequest<int>
                    {
                    }
                }

                public enum LibStatus
                {
                    None,
                }
            }
            """;

        const string Consumer = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Consumer
            {
                public sealed record AppRequest(int Value) : IRequest<int>;

                public sealed class AppRequestHandler : IRequestHandler<AppRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(AppRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Value));
                }
            }
            """;

        MetadataReference libraryReference = DispatcherGeneratorTestHost.CompileToReference(
            [Library],
            "RA.Utilities.Dispatcher.Tests.ReferencedLibrary");

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [libraryReference]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::Lib.LibRequest request");
        source.Should().Contain("global::Lib.LibRequestHandler handler =");
        source.Should().Contain("Send(global::Lib.LibStructRequest request");
        source.Should().Contain("Publish(global::Lib.LibNotification notification");
        source.Should().NotContain("LibInternalRequest");
        source.Should().NotContain("LibAbstractRequest");
        source.Should().NotContain("LibGenericRequest");
        source.Should().NotContain("LibHiddenRequest");
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithReferencedHandlerImplementingBothContracts_ReportsDsag009()
    {
        // Arrange
        const string Library = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Lib
            {
                public sealed record LibRequest(int Value) : IRequest<int>;

                public sealed class LibBothHandler : IRequestHandler<LibRequest>, IRequestHandler<LibRequest, int>
                {
                    ValueTask<Result> IRequestHandler<LibRequest>.HandleAsync(LibRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());

                    ValueTask<Result<int>> IRequestHandler<LibRequest, int>.HandleAsync(LibRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Value));
                }
            }
            """;

        const string Consumer = """
            namespace Consumer
            {
                public sealed class Marker
                {
                }
            }
            """;

        MetadataReference libraryReference = DispatcherGeneratorTestHost.CompileToReference(
            [Library],
            "RA.Utilities.Dispatcher.Tests.DualContractLibrary");

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [libraryReference]);

        // Assert
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG009").Subject;
        diagnostic.GetMessage().Should().Contain("LibBothHandler");
    }

    [Fact]
    public void Generate_WhenModuleInitializerAttributeIsUnavailable_ReportsDsag001AndEmitsNothing()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class OrderPlaced : INotification
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGeneratorWithoutModuleInitializer([Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG001").Subject;
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
        diagnostic.Location.Kind.Should().Be(LocationKind.None);
    }

    [Fact]
    public void Generate_WhenDispatcherRuntimeLacksHandlerContracts_SkipsReferencedHandlers()
    {
        // Arrange: a stand-in "RA.Utilities.Dispatcher" assembly that exposes only IDispatcher, so
        // the compilation has no handler contracts while a referenced library still names the
        // runtime assembly (a version mismatch scenario).
        const string StubRuntime = """
            namespace RA.Utilities.Dispatcher.Abstractions
            {
                public interface IDispatcher
                {
                }
            }
            """;

        const string Library = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Lib
            {
                public sealed class LibMarker
                {
                    public IDispatcher? Dispatcher { get; set; }
                }
            }
            """;

        const string Consumer = """
            namespace Consumer
            {
                public sealed class Marker
                {
                }
            }
            """;

        MetadataReference stubRuntime = DispatcherGeneratorTestHost.CompileToReference(
            [StubRuntime],
            "RA.Utilities.Dispatcher",
            includeRuntime: false);
        MetadataReference libraryReference = DispatcherGeneratorTestHost.CompileToReference(
            [Library],
            "RA.Utilities.Dispatcher.Tests.StubConsumer",
            additionalReferences: [stubRuntime],
            includeRuntime: false);

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [stubRuntime, libraryReference],
            includeRuntime: false);

        // Assert: without the runtime contracts no dispatch is generated and no module-initializer
        // diagnostic is reported (the contracts guard precedes it).
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithModuleReference_SkipsNonAssemblyReferences()
    {
        // Arrange
        using ModuleMetadata module = DispatcherGeneratorTestHost.EmitModule(
            ["namespace Standalone { public sealed class Helper { } }"],
            "RA.Utilities.Dispatcher.Tests.StandaloneModule");
        MetadataReference moduleReference = module.GetReference();

        const string Consumer = """
            namespace Consumer
            {
                public sealed class Marker
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [moduleReference]);

        // Assert: a netmodule resolves to a module symbol, not an assembly symbol, so it is skipped.
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithSameNamedAmbiguousMessages_ReportsDsag006Once()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace First
            {
                public sealed class Ambiguous : IRequest<int>, IRequest<string>
                {
                }
            }

            namespace Second
            {
                public sealed class Ambiguous : IRequest<int>, IRequest<string>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert: diagnostics are deduplicated per descriptor and type name.
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG006");
    }

    [Fact]
    public void Generate_WithSameNamedUnhandledRequests_ReportsDsag007Once()
    {
        // Arrange
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace First
            {
                public sealed class Ping : IRequest<int>
                {
                }
            }

            namespace Second
            {
                public sealed class Ping : IRequest<int>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert: diagnostics are deduplicated per descriptor and type name.
        runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG007");
    }

    [Fact]
    public void Generate_WithOnlyDiagnosticHandlers_ReportsMissingHandlerAndEmitsFallbackDispatch()
    {
        // Arrange
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class Ping : IRequest<int>
                {
                }

                public sealed class GenericHandler<T> : IRequestHandler<Ping, int>
                {
                    public ValueTask<Result<int>> HandleAsync(Ping request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }
            }
            """;

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert: the generic handler is not a usable handler, so the message falls back to the
        // interface-resolved dispatch and is reported as unhandled.
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::TestApp.Ping request");
        source.Should().Contain("IRequestHandler<global::TestApp.Ping, int>");
        runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG007");
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
    }

    [Fact]
    public void Generate_WithDuplicateInterfaceList_EmitsSingleDispatch()
    {
        // Arrange: the duplicate interface is a compile error, but the generator still has to bind
        // the response contract exactly once.
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public sealed class Duplicate : IRequest<int>, IRequest<int>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) =
            DispatcherGeneratorTestHost.RunDispatcherGenerator([Scenario]);

        // Assert: the identical response contracts collapse, so the message is not ambiguous.
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::TestApp.Duplicate request");
        runResult.Diagnostics.Should().NotContain(diagnostic => diagnostic.Id == "DSAG006");
    }

    [Fact]
    public void Generate_WithPointerResponseMessage_ReportsDsag008AndEmitsNothing()
    {
        // Arrange: a pointer type argument is not valid C#, but generators run over erroneous code
        // too, so the pointer-response guard must hold.
        const string Scenario = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public unsafe sealed class PointerResponse : IRequest<int*>
                {
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Scenario],
            allowUnsafe: true);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG008");
    }

    [Fact]
    public void Generate_WithReferencedHandlerForUnreferencedMessage_ReportsDsag009()
    {
        // Arrange: the handler library is compiled against a message library the consumer does not
        // reference, so the handler's request type is an unresolved (error) symbol.
        const string Messages = """
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Cross
            {
                public sealed class CrossRequest : IRequest<int>
                {
                }
            }
            """;

        const string HandlerLibrary = """
            using System.Threading;
            using System.Threading.Tasks;
            using Cross;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Lib
            {
                public sealed class CrossHandler : IRequestHandler<CrossRequest>, IRequestHandler<CrossRequest, int>
                {
                    ValueTask<Result> IRequestHandler<CrossRequest>.HandleAsync(CrossRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());

                    ValueTask<Result<int>> IRequestHandler<CrossRequest, int>.HandleAsync(CrossRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }
            }
            """;

        const string Consumer = """
            namespace Consumer
            {
                public sealed class Marker
                {
                }
            }
            """;

        MetadataReference messageReference = DispatcherGeneratorTestHost.CompileToReference(
            [Messages],
            "RA.Utilities.Dispatcher.Tests.CrossMessages");
        MetadataReference handlerReference = DispatcherGeneratorTestHost.CompileToReference(
            [HandlerLibrary],
            "RA.Utilities.Dispatcher.Tests.CrossHandlerLibrary",
            additionalReferences: [messageReference]);

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [handlerReference]);

        // Assert
        runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG009");
    }

    [Fact]
    public void Generate_WithPointerRequestDualContractHandler_ReportsDsag009()
    {
        // Arrange: a pointer type argument is not valid C#, but generators run over erroneous code
        // too; the DSAG009 message must render the pointer request name without a global:: prefix.
        const string Scenario = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace TestApp
            {
                public unsafe sealed class PointerHandler : IRequestHandler<int*>, IRequestHandler<int*, int>
                {
                    ValueTask<Result> IRequestHandler<int*>.HandleAsync(int* request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success());

                    ValueTask<Result<int>> IRequestHandler<int*, int>.HandleAsync(int* request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(0));
                }
            }
            """;

        // Act
        (_, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Scenario],
            allowUnsafe: true);

        // Assert
        Diagnostic diagnostic = runResult.Diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "DSAG009").Subject;
        diagnostic.GetMessage().Should().Contain("PointerHandler").And.Contain("int*");
    }

    [Fact]
    public void Generate_WithReferencedPointerResponseMessage_SkipsIt()
    {
        // Arrange: a referenced library exposes a message whose response is a pointer. C# cannot
        // declare that, so the library is built through metadata emission; such messages cannot be
        // represented in the generated dispatch and are silently skipped (no diagnostic, because
        // the declaring assembly is not this compilation).
        const string Consumer = """
            using System.Threading;
            using System.Threading.Tasks;
            using RA.Utilities.Core.Results;
            using RA.Utilities.Dispatcher.Abstractions;

            namespace Consumer
            {
                public sealed record AppRequest(int Value) : IRequest<int>;

                public sealed class AppRequestHandler : IRequestHandler<AppRequest, int>
                {
                    public ValueTask<Result<int>> HandleAsync(AppRequest request, CancellationToken cancellationToken)
                        => ValueTask.FromResult(Result.Success(request.Value));
                }
            }
            """;

        MetadataReference pointerLibrary = DispatcherGeneratorTestHost.CreatePointerResponseMessageReference("Lib", "PointerResponseRequest");

        // Act
        (Compilation output, GeneratorDriverRunResult runResult) = DispatcherGeneratorTestHost.RunDispatcherGenerator(
            [Consumer],
            additionalReferences: [pointerLibrary]);

        // Assert
        string source = DispatcherGeneratorTestHost.TryGetGeneratedSource(runResult, DispatcherGeneratorTestHost.DispatcherHintName)!;
        source.Should().Contain("Send(global::Consumer.AppRequest request");
        source.Should().NotContain("PointerResponseRequest");
        runResult.Diagnostics.Should().BeEmpty();
        DispatcherGeneratorTestHost.GetCompilationErrors(output).Should().BeEmpty();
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
            new global::RA.Utilities.Dispatcher.Generators.DispatcherImplementationGenerator(),
            [Scenario]);

        // Assert
        DispatcherGeneratorTestHost.GetGeneratedSources(runResult).Should().BeEmpty();
        runResult.Diagnostics.Should().BeEmpty();
    }
}
