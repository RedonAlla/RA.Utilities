using System.Linq;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using RA.Utilities.Dispatcher.Generators;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for the generator diagnostic descriptors.
/// </summary>
public class GeneratorDiagnosticsTests
{
    private static DiagnosticDescriptor[] Descriptors() =>
    [
        Diagnostics.ModuleInitializersUnavailable,
        Diagnostics.GenericHandlerNotSupported,
        Diagnostics.HandlerNotAccessible,
        Diagnostics.StructHandlerNotSupported,
        Diagnostics.DuplicateRequestHandler,
        Diagnostics.MessageInheritsMultipleMessageInterfaces,
        Diagnostics.RequestMessageHasNoHandler,
        Diagnostics.MessageNotSupportedByGeneratedDispatch,
        Diagnostics.HandlerImplementsBothContracts,
        Diagnostics.GenericBehaviorNotInjected,
    ];

    [Fact]
    public void Descriptors_HaveStableIdentifiersAndCategory()
    {
        // Act
        DiagnosticDescriptor[] descriptors = Descriptors();

        // Assert
        descriptors.Select(static descriptor => descriptor.Id)
            .Should().Equal("DSAG001", "DSAG002", "DSAG003", "DSAG004", "DSAG005", "DSAG006", "DSAG007", "DSAG008", "DSAG009", "DSAG010");
        descriptors.Should().OnlyHaveUniqueItems(static descriptor => descriptor.Id);
        descriptors.Should().OnlyContain(
            static descriptor => descriptor.Category == "RA.Utilities.Dispatcher.Generators" && descriptor.IsEnabledByDefault);
    }

    [Fact]
    public void Descriptors_HaveExpectedSeverities()
    {
        // Assert
        Diagnostics.ModuleInitializersUnavailable.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
        Diagnostics.GenericHandlerNotSupported.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
        Diagnostics.HandlerNotAccessible.DefaultSeverity.Should().Be(DiagnosticSeverity.Error);
        Diagnostics.StructHandlerNotSupported.DefaultSeverity.Should().Be(DiagnosticSeverity.Error);
        Diagnostics.DuplicateRequestHandler.DefaultSeverity.Should().Be(DiagnosticSeverity.Error);
        Diagnostics.MessageInheritsMultipleMessageInterfaces.DefaultSeverity.Should().Be(DiagnosticSeverity.Error);
        Diagnostics.RequestMessageHasNoHandler.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
        Diagnostics.MessageNotSupportedByGeneratedDispatch.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
        Diagnostics.HandlerImplementsBothContracts.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
        Diagnostics.GenericBehaviorNotInjected.DefaultSeverity.Should().Be(DiagnosticSeverity.Warning);
    }
}
