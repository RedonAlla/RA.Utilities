using System.Collections.Immutable;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RA.Utilities.Dispatcher.Generators;
using RA.Utilities.Dispatcher.Generators.Models;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for the incremental generator models and inputs: value equality,
/// hashing, and the diagnostic-carrying variants.
/// </summary>
public class DispatcherModelTests
{
    private static readonly Location RealLocation = CSharpSyntaxTree.ParseText("class C { }").GetRoot().GetLocation();

    [Fact]
    public void MessageModel_Equality_IgnoresLocation()
    {
        // Arrange
        var first = MessageModel.Create(
            MessageKind.RequestResponse,
            "global::A",
            "A",
            "global::B",
            responseIsValueType: false,
            messageIsValueType: false,
            Location.None);
        var sameValues = MessageModel.Create(
            MessageKind.RequestResponse,
            "global::A",
            "A",
            "global::B",
            responseIsValueType: false,
            messageIsValueType: false,
            RealLocation);
        var differentKind = MessageModel.Create(
            MessageKind.VoidRequest,
            "global::A",
            "A",
            "global::B",
            responseIsValueType: false,
            messageIsValueType: false,
            Location.None);
        var differentResponse = MessageModel.Create(
            MessageKind.RequestResponse,
            "global::A",
            "A",
            "global::C",
            responseIsValueType: false,
            messageIsValueType: false,
            Location.None);

        // Assert
        first.Equals(sameValues).Should().BeTrue();
        first.GetHashCode().Should().Be(sameValues.GetHashCode());
        first.Equals(differentKind).Should().BeFalse();
        first.Equals(differentResponse).Should().BeFalse();
        first.Equals((object)sameValues).Should().BeTrue();
        first.Equals(null).Should().BeFalse();
        first.Equals("not-a-model").Should().BeFalse();
    }

    [Fact]
    public void MessageModel_CreateDiagnostic_CarriesDiagnostic()
    {
        // Arrange
        var diagnostic = new DiagnosticModel(Diagnostics.MessageNotSupportedByGeneratedDispatch, RealLocation, "Hidden");

        // Act
        var model = MessageModel.CreateDiagnostic(diagnostic, "Hidden");

        // Assert
        model.IsDiagnostic.Should().BeTrue();
        model.Diagnostic.Should().Be(diagnostic);
        model.Kind.Should().Be(MessageKind.VoidRequest);
        model.MessageFullyQualifiedName.Should().BeEmpty();
        model.ResponseFullyQualifiedName.Should().BeNull();
        model.Location.Should().Be(RealLocation);
        model.GetHashCode().Should().Be(model.GetHashCode());
    }

    [Fact]
    public void HandlerModel_Equality_IgnoresLocation()
    {
        // Arrange
        var first = HandlerModel.Create(
            HandlerKind.PipelineBehavior,
            "global::Behavior",
            "global::IPipelineBehavior<global::Request, int>",
            "global::Request",
            "Behavior",
            order: 3,
            Location.None);
        var sameValues = HandlerModel.Create(
            HandlerKind.PipelineBehavior,
            "global::Behavior",
            "global::IPipelineBehavior<global::Request, int>",
            "global::Request",
            "Behavior",
            order: 3,
            RealLocation);
        var differentOrder = HandlerModel.Create(
            HandlerKind.PipelineBehavior,
            "global::Behavior",
            "global::IPipelineBehavior<global::Request, int>",
            "global::Request",
            "Behavior",
            order: 4,
            Location.None);
        var differentKind = HandlerModel.Create(
            HandlerKind.NotificationBehavior,
            "global::Behavior",
            "global::IPipelineBehavior<global::Request, int>",
            "global::Request",
            "Behavior",
            order: 3,
            Location.None);

        // Assert
        first.Equals(sameValues).Should().BeTrue();
        first.GetHashCode().Should().Be(sameValues.GetHashCode());
        first.Equals(differentOrder).Should().BeFalse();
        first.Equals(differentKind).Should().BeFalse();
        first.Equals((object)sameValues).Should().BeTrue();
        first.Equals(null).Should().BeFalse();
        first.Equals("not-a-model").Should().BeFalse();
    }

    [Fact]
    public void HandlerModel_CreateDiagnostic_CarriesDiagnostic()
    {
        // Arrange
        var diagnostic = new DiagnosticModel(Diagnostics.StructHandlerNotSupported, RealLocation, "StructHandler");

        // Act
        var model = HandlerModel.CreateDiagnostic(diagnostic, "StructHandler");

        // Assert
        model.IsDiagnostic.Should().BeTrue();
        model.Diagnostic.Should().Be(diagnostic);
        model.Kind.Should().Be(HandlerKind.RequestResponse);
        model.HandlerFullyQualifiedName.Should().BeEmpty();
        model.InterfaceFullyQualifiedName.Should().BeEmpty();
        model.RequestFullyQualifiedName.Should().BeEmpty();
        model.Order.Should().Be(0);
        model.Location.Should().Be(RealLocation);
    }

    [Fact]
    public void DiagnosticModel_Equality_UsesDescriptorAndLocation()
    {
        // Arrange
        var first = new DiagnosticModel(Diagnostics.HandlerNotAccessible, RealLocation, "A");
        var sameDescriptorAndLocation = new DiagnosticModel(Diagnostics.HandlerNotAccessible, RealLocation, "B");
        var differentLocation = new DiagnosticModel(Diagnostics.HandlerNotAccessible, Location.None, "A");
        var differentDescriptor = new DiagnosticModel(Diagnostics.StructHandlerNotSupported, RealLocation, "A");

        // Assert
        first.Equals(sameDescriptorAndLocation).Should().BeTrue();
        first.GetHashCode().Should().Be(sameDescriptorAndLocation.GetHashCode());
        first.Equals(differentLocation).Should().BeFalse();
        first.Equals(differentDescriptor).Should().BeFalse();
        first.Equals((object)sameDescriptorAndLocation).Should().BeTrue();
        first.Equals(null).Should().BeFalse();
        first.Equals("not-a-diagnostic").Should().BeFalse();
    }

    [Fact]
    public void DispatcherInputs_Equality_ComparesAllFields()
    {
        // Arrange
        var message = MessageModel.Create(
            MessageKind.Notification,
            "global::Notification",
            "Notification",
            null,
            responseIsValueType: false,
            messageIsValueType: false,
            Location.None);
        var handler = HandlerModel.Create(
            HandlerKind.Notification,
            "global::NotificationHandler",
            "global::INotificationHandler<global::Notification>",
            string.Empty,
            "NotificationHandler",
            order: 0,
            Location.None);
        var referenced = new ReferencedAssemblyModels(
            ImmutableArray.Create(message),
            ImmutableArray.Create(handler));

        DispatcherInputs first = CreateInputs(message, handler, referenced, contractsPresent: true);
        DispatcherInputs sameValues = CreateInputs(message, handler, referenced, contractsPresent: true);
        DispatcherInputs differentContracts = CreateInputs(message, handler, referenced, contractsPresent: false);

        // Assert
        first.Equals(sameValues).Should().BeTrue();
        first.GetHashCode().Should().Be(sameValues.GetHashCode());
        first.Equals(differentContracts).Should().BeFalse();
        first.Equals((object)sameValues).Should().BeTrue();
        first.Equals(null).Should().BeFalse();
        first.Equals("not-inputs").Should().BeFalse();
    }

    [Fact]
    public void ReferencedAssemblyModels_Equality_ComparesBothArrays()
    {
        // Arrange
        var message = MessageModel.Create(
            MessageKind.VoidRequest,
            "global::Request",
            "Request",
            null,
            responseIsValueType: false,
            messageIsValueType: false,
            Location.None);
        var first = new ReferencedAssemblyModels(ImmutableArray.Create(message), ImmutableArray<HandlerModel>.Empty);
        var sameValues = new ReferencedAssemblyModels(ImmutableArray.Create(message), ImmutableArray<HandlerModel>.Empty);
        var differentMessages = new ReferencedAssemblyModels(ImmutableArray<MessageModel>.Empty, ImmutableArray<HandlerModel>.Empty);

        // Assert
        first.Equals(sameValues).Should().BeTrue();
        first.GetHashCode().Should().Be(sameValues.GetHashCode());
        first.Equals(differentMessages).Should().BeFalse();
        first.Equals((object)sameValues).Should().BeTrue();
        first.Equals(null).Should().BeFalse();
        first.Equals("not-models").Should().BeFalse();
    }

    private static DispatcherInputs CreateInputs(
        MessageModel message,
        HandlerModel handler,
        ReferencedAssemblyModels referenced,
        bool contractsPresent) =>
        new(
            ImmutableArray.Create(message),
            ImmutableArray.Create(handler),
            referenced,
            contractsPresent,
            moduleInitializersSupported: true,
            initializerDisabled: false);
}
