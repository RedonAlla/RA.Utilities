using System;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RA.Utilities.Api.Generators;
using RA.Utilities.Api.Generators.Models;

namespace RA.Utilities.Api.Tests.Generators;

/// <summary>
/// Contains unit tests for the incremental pipeline models <see cref="DiagnosticModel"/> and
/// <see cref="EndpointModel"/>, whose value equality drives generator caching.
/// </summary>
public class EndpointModelTests
{
    private static Location CreateLocation(string source) =>
        CSharpSyntaxTree.ParseText(source).GetRoot().GetLocation();

    private static EndpointModel CreateModel(
        EndpointKind kind = EndpointKind.Group,
        string fullyQualifiedName = "global::Sample.Group",
        string typeName = "Group",
        string? groupNameConstant = "Todos",
        Location? location = null) =>
        EndpointModel.Create(kind, fullyQualifiedName, typeName, groupNameConstant, location ?? Location.None);

    [Fact]
    public void DiagnosticModel_ShouldCompareDescriptorAndLocationByReference()
    {
        // Arrange
        Location location = CreateLocation("class C { }");
        var first = new DiagnosticModel(Diagnostics.DuplicateGroupName, location, "argument");
        var equal = new DiagnosticModel(Diagnostics.DuplicateGroupName, location);
        var otherDescriptor = new DiagnosticModel(Diagnostics.UnknownGroupName, location);
        var otherLocation = new DiagnosticModel(Diagnostics.DuplicateGroupName, Location.None);

        // Assert
        first.Equals(equal).Should().BeTrue();
        first.Equals(otherDescriptor).Should().BeFalse();
        first.Equals(otherLocation).Should().BeFalse();
        first.GetHashCode().Should().Be(equal.GetHashCode());
    }

    [Fact]
    public void DiagnosticModel_EqualsObject_ShouldHandleUnrelatedValues()
    {
        // Arrange
        var diagnostic = new DiagnosticModel(Diagnostics.DuplicateGroupName, Location.None);
        var equal = new DiagnosticModel(Diagnostics.DuplicateGroupName, Location.None);

        // Assert
        diagnostic.Equals((object)equal).Should().BeTrue();
        diagnostic.Equals("not a diagnostic").Should().BeFalse();
        diagnostic.Equals((object?)null).Should().BeFalse();
    }

    [Fact]
    public void EndpointModel_WithEqualValues_ShouldBeEqualAndShareHashCode()
    {
        // Arrange
        EndpointModel model = CreateModel();
        EndpointModel equal = CreateModel();

        // Assert
        model.Equals(equal).Should().BeTrue();
        model.Equals((object)equal).Should().BeTrue();
        model.GetHashCode().Should().Be(equal.GetHashCode());
    }

    [Fact]
    public void EndpointModel_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        EndpointModel model = CreateModel();
        Location otherLocation = CreateLocation("class D { }");

        // Act & Assert
        model.Equals(CreateModel(kind: EndpointKind.Endpoint)).Should().BeFalse();
        model.Equals(CreateModel(fullyQualifiedName: "global::Sample.Other")).Should().BeFalse();
        model.Equals(CreateModel(typeName: "Other")).Should().BeFalse();
        model.Equals(CreateModel(groupNameConstant: "Other")).Should().BeFalse();
        model.Equals(CreateModel(groupNameConstant: null)).Should().BeFalse();
        model.Equals(CreateModel(location: otherLocation)).Should().BeFalse();
    }

    [Fact]
    public void EndpointModel_WhenDiagnosticsDiffer_ShouldNotBeEqual()
    {
        // Arrange
        EndpointModel sourceModel = CreateModel();
        var diagnosticModel = EndpointModel.CreateDiagnostic(
            EndpointKind.Group,
            new DiagnosticModel(Diagnostics.GenericTypeNotSupported, Location.None, "Group"));

        // Assert
        sourceModel.Equals(diagnosticModel).Should().BeFalse();
        diagnosticModel.IsDiagnostic.Should().BeTrue();
        sourceModel.IsDiagnostic.Should().BeFalse();
    }

    [Fact]
    public void EndpointModel_WhenDiagnosticsMatch_ShouldBeEqual()
    {
        // Arrange
        DiagnosticModel diagnostic = new(Diagnostics.GenericTypeNotSupported, Location.None, "Group");
        var first = EndpointModel.CreateDiagnostic(EndpointKind.Group, diagnostic);
        var second = EndpointModel.CreateDiagnostic(EndpointKind.Group, diagnostic);

        // Assert
        first.Equals(second).Should().BeTrue();
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void EndpointModel_EqualsObject_ShouldHandleUnrelatedValues()
    {
        // Arrange
        EndpointModel model = CreateModel();

        // Assert
        model.Equals("not a model").Should().BeFalse();
        model.Equals((object?)null).Should().BeFalse();
    }
}
