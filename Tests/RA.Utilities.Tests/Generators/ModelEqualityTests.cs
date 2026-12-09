using System.Collections.Immutable;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RA.Utilities.Feature.Generators;
using RA.Utilities.Feature.Generators.Models;

namespace RA.Utilities.Tests.Generators;

/// <summary>
/// Contains coverage tests for the value-equality members of the incremental pipeline models.
/// </summary>
public class ModelEqualityTests
{
    private static readonly Location FirstLocation = Location.Create(
        "First.cs",
        new TextSpan(0, 1),
        new LinePositionSpan(new LinePosition(0, 0), new LinePosition(0, 1)));

    private static readonly Location SecondLocation = Location.Create(
        "Second.cs",
        new TextSpan(0, 1),
        new LinePositionSpan(new LinePosition(0, 0), new LinePosition(0, 1)));

    private static HandlerModel CreateHandler(
        HandlerKind kind = HandlerKind.RequestResponse,
        string handler = "global::Sample.Handler",
        string @interface = "global::Sample.IRequestHandler<global::Sample.Request, int>",
        string request = "global::Sample.Request",
        string typeName = "Handler") =>
        HandlerModel.Create(kind, handler, @interface, request, typeName, FirstLocation);

    private static MessageModel CreateMessage(
        MessageKind kind = MessageKind.RequestResponse,
        string message = "global::Sample.Request",
        string typeName = "Request",
        string? response = "global::System.Int32",
        bool responseIsValueType = true,
        bool messageIsValueType = false) =>
        MessageModel.Create(kind, message, typeName, response, responseIsValueType, messageIsValueType, FirstLocation);

    private static MediatorInputs CreateInputs(
        ImmutableArray<MessageModel>? messages = null,
        ImmutableArray<HandlerModel>? handlers = null,
        ReferencedAssemblyModels? referenced = null,
        bool contractsPresent = true,
        bool moduleInitializersSupported = true,
        bool initializerDisabled = false) =>
        new(
            messages ?? ImmutableArray.Create(CreateMessage()),
            handlers ?? ImmutableArray.Create(CreateHandler()),
            referenced ?? new ReferencedAssemblyModels(ImmutableArray.Create(CreateMessage()), ImmutableArray.Create(CreateHandler())),
            contractsPresent,
            moduleInitializersSupported,
            initializerDisabled);

    [Fact]
    public void DiagnosticModel_Equality_UsesDescriptorAndLocation()
    {
        // Arrange
        DiagnosticModel model = new(Diagnostics.GenericHandlerNotSupported, FirstLocation, "Handler");
        DiagnosticModel same = new(Diagnostics.GenericHandlerNotSupported, FirstLocation, "Handler");
        DiagnosticModel differentDescriptor = new(Diagnostics.GenericBehaviorNotInjected, FirstLocation, "Handler");
        DiagnosticModel differentLocation = new(Diagnostics.GenericHandlerNotSupported, SecondLocation, "Handler");

        // Assert
        model.Equals(same).Should().BeTrue();
        model.GetHashCode().Should().Be(same.GetHashCode());
        model.Equals(differentDescriptor).Should().BeFalse();
        model.Equals(differentLocation).Should().BeFalse();
        model.Equals((object)same).Should().BeTrue();
        model.Equals(null).Should().BeFalse();
        model.Equals("not-a-diagnostic").Should().BeFalse();
    }

    [Fact]
    public void HandlerModel_Equality_ComparesEveryField()
    {
        // Arrange
        HandlerModel model = CreateHandler();

        // Assert
        model.Equals(CreateHandler()).Should().BeTrue();
        model.GetHashCode().Should().Be(CreateHandler().GetHashCode());
        model.Equals(CreateHandler(kind: HandlerKind.VoidRequest)).Should().BeFalse();
        model.Equals(CreateHandler(handler: "global::Sample.OtherHandler")).Should().BeFalse();
        model.Equals(CreateHandler(@interface: "global::Sample.IRequestHandler<global::Sample.Request>")).Should().BeFalse();
        model.Equals(CreateHandler(request: "global::Sample.OtherRequest")).Should().BeFalse();
        model.Equals(CreateHandler(typeName: "OtherHandler")).Should().BeFalse();
        model.Equals((object)CreateHandler()).Should().BeTrue();
        model.Equals(null).Should().BeFalse();
        model.Equals("not-a-handler").Should().BeFalse();
        model.IsDiagnostic.Should().BeFalse();
    }

    [Fact]
    public void HandlerModel_Equality_ExcludesTheLocation()
    {
        // Arrange
        HandlerModel first = CreateHandler();
        var second = HandlerModel.Create(
            HandlerKind.RequestResponse,
            "global::Sample.Handler",
            "global::Sample.IRequestHandler<global::Sample.Request, int>",
            "global::Sample.Request",
            "Handler",
            SecondLocation);

        // Assert
        first.Equals(second).Should().BeTrue();
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void HandlerModel_Diagnostic_FlagsAndParticipatesInEquality()
    {
        // Arrange
        DiagnosticModel diagnostic = new(Diagnostics.GenericHandlerNotSupported, FirstLocation, "Handler");
        var diagnosticModel = HandlerModel.CreateDiagnostic(diagnostic, "Handler");

        // Assert
        diagnosticModel.IsDiagnostic.Should().BeTrue();
        diagnosticModel.Diagnostic.Should().NotBeNull();
        diagnosticModel.Equals(CreateHandler()).Should().BeFalse();
        diagnosticModel.GetHashCode().Should().NotBe(CreateHandler().GetHashCode());
    }

    [Fact]
    public void MessageModel_Equality_ComparesEveryField()
    {
        // Arrange
        MessageModel model = CreateMessage();

        // Assert
        model.Equals(CreateMessage()).Should().BeTrue();
        model.GetHashCode().Should().Be(CreateMessage().GetHashCode());
        model.Equals(CreateMessage(kind: MessageKind.VoidRequest)).Should().BeFalse();
        model.Equals(CreateMessage(message: "global::Sample.OtherRequest")).Should().BeFalse();
        model.Equals(CreateMessage(typeName: "OtherRequest")).Should().BeFalse();
        model.Equals(CreateMessage(response: "global::System.String", responseIsValueType: false)).Should().BeFalse();
        model.Equals(CreateMessage(response: null, responseIsValueType: false)).Should().BeFalse();
        model.Equals(CreateMessage(messageIsValueType: true)).Should().BeFalse();
        model.Equals((object)CreateMessage()).Should().BeTrue();
        model.Equals(null).Should().BeFalse();
        model.Equals("not-a-message").Should().BeFalse();
        model.IsDiagnostic.Should().BeFalse();
    }

    [Fact]
    public void MessageModel_Equality_ExcludesTheLocation()
    {
        // Arrange
        MessageModel first = CreateMessage();
        var second = MessageModel.Create(
            MessageKind.RequestResponse,
            "global::Sample.Request",
            "Request",
            "global::System.Int32",
            true,
            false,
            SecondLocation);

        // Assert
        first.Equals(second).Should().BeTrue();
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void MessageModel_VoidAndDiagnosticModels_AreDistinguished()
    {
        // Arrange
        DiagnosticModel diagnostic = new(Diagnostics.RequestMessageHasNoHandler, FirstLocation, "Request");
        var diagnosticModel = MessageModel.CreateDiagnostic(diagnostic, "Request");
        MessageModel voidMessage = CreateMessage(kind: MessageKind.VoidRequest, response: null, responseIsValueType: false);

        // Assert
        diagnosticModel.IsDiagnostic.Should().BeTrue();
        diagnosticModel.Equals(voidMessage).Should().BeFalse();
        diagnosticModel.GetHashCode().Should().NotBe(voidMessage.GetHashCode());
        CreateMessage(kind: MessageKind.VoidRequest, response: null, responseIsValueType: false)
            .Equals(voidMessage)
            .Should()
            .BeTrue();
    }

    [Fact]
    public void MediatorInputs_Equality_ComparesAllInputs()
    {
        // Arrange
        MediatorInputs inputs = CreateInputs();

        // Assert
        inputs.Equals(CreateInputs()).Should().BeTrue();
        inputs.GetHashCode().Should().Be(CreateInputs().GetHashCode());
        inputs.Equals(CreateInputs(messages: ImmutableArray<MessageModel>.Empty)).Should().BeFalse();
        inputs.Equals(CreateInputs(handlers: ImmutableArray<HandlerModel>.Empty)).Should().BeFalse();
        inputs.Equals(CreateInputs(referenced: new ReferencedAssemblyModels(
            ImmutableArray<MessageModel>.Empty,
            ImmutableArray<HandlerModel>.Empty))).Should().BeFalse();
        inputs.Equals(CreateInputs(contractsPresent: false)).Should().BeFalse();
        inputs.Equals(CreateInputs(moduleInitializersSupported: false)).Should().BeFalse();
        inputs.Equals(CreateInputs(initializerDisabled: true)).Should().BeFalse();
        inputs.Equals((object)CreateInputs()).Should().BeTrue();
        inputs.Equals(null).Should().BeFalse();
        inputs.Equals("not-inputs").Should().BeFalse();
    }

    [Fact]
    public void ReferencedAssemblyModels_Equality_ComparesMessagesAndHandlers()
    {
        // Arrange
        ReferencedAssemblyModels models = new(
            ImmutableArray.Create(CreateMessage()),
            ImmutableArray.Create(CreateHandler()));

        // Assert
        models.Equals(new ReferencedAssemblyModels(
            ImmutableArray.Create(CreateMessage()),
            ImmutableArray.Create(CreateHandler()))).Should().BeTrue();
        models.GetHashCode().Should().Be(new ReferencedAssemblyModels(
            ImmutableArray.Create(CreateMessage()),
            ImmutableArray.Create(CreateHandler())).GetHashCode());
        models.Equals(new ReferencedAssemblyModels(
            ImmutableArray<MessageModel>.Empty,
            ImmutableArray.Create(CreateHandler()))).Should().BeFalse();
        models.Equals(new ReferencedAssemblyModels(
            ImmutableArray.Create(CreateMessage()),
            ImmutableArray<HandlerModel>.Empty)).Should().BeFalse();
        models.Equals((object)new ReferencedAssemblyModels(
            ImmutableArray.Create(CreateMessage()),
            ImmutableArray.Create(CreateHandler()))).Should().BeTrue();
        models.Equals(null).Should().BeFalse();
        models.Equals("not-models").Should().BeFalse();
    }
}
