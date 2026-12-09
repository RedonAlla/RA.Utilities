using System.Collections.Immutable;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RA.Utilities.Integrations.Generators;
using RA.Utilities.Integrations.Generators.Models;

namespace RA.Utilities.Integrations.Tests.Generators;

/// <summary>
/// Contains unit tests for the model structs used by the <see cref="RequestParameterGenerator"/> pipeline.
/// </summary>
public class RequestModelsTests
{
    /// <summary>
    /// A location used by the diagnostic model tests.
    /// </summary>
    private static readonly Location TestLocation = CSharpSyntaxTree.ParseText("class C { }").GetRoot().GetLocation();

    /// <summary>
    /// Verifies that a property model exposes its values and resolves the emitted parameter name.
    /// </summary>
    [Fact]
    public void PropertyModel_ShouldExposeValuesAndResolveParameterName()
    {
        // Arrange
        var model = new PropertyModel("CategoryId", PropertyKind.Enumerable, null);
        var overridden = new PropertyModel("SortBy", PropertyKind.Scalar, "sort_by");

        // Assert
        model.Name.Should().Be("CategoryId");
        model.Kind.Should().Be(PropertyKind.Enumerable);
        model.NameOverride.Should().BeNull();
        model.ParameterName.Should().Be("CategoryId");
        overridden.ParameterName.Should().Be("sort_by");
    }

    /// <summary>
    /// Verifies that property models compare and hash by value.
    /// </summary>
    [Fact]
    public void PropertyModel_Equality_ShouldBeValueBased()
    {
        // Arrange
        var model = new PropertyModel("Name", PropertyKind.Scalar, "n");
        var same = new PropertyModel("Name", PropertyKind.Scalar, "n");
        var differentName = new PropertyModel("Other", PropertyKind.Scalar, "n");
        var differentKind = new PropertyModel("Name", PropertyKind.Dictionary, "n");
        var differentOverride = new PropertyModel("Name", PropertyKind.Scalar, null);

        // Act / Assert
        model.Equals(same).Should().BeTrue();
        model.Equals(differentName).Should().BeFalse();
        model.Equals(differentKind).Should().BeFalse();
        model.Equals(differentOverride).Should().BeFalse();

        model.Equals((object)same).Should().BeTrue();
        model.Equals("not a model").Should().BeFalse();
        model.Equals(null).Should().BeFalse();

        model.GetHashCode().Should().Be(same.GetHashCode());
        model.GetHashCode().Should().NotBe(differentName.GetHashCode());
        differentOverride.GetHashCode().Should().Be(
            new PropertyModel("Name", PropertyKind.Scalar, null).GetHashCode());
    }

    /// <summary>
    /// Verifies that containing type models compare and hash by value.
    /// </summary>
    [Fact]
    public void ContainingTypeModel_Equality_ShouldBeValueBased()
    {
        // Arrange
        var model = new ContainingTypeModel("Outer<T>", ImmutableArray.Create("T"), false);
        var same = new ContainingTypeModel("Outer<T>", ImmutableArray.Create("T"), false);
        var differentName = new ContainingTypeModel("Other<T>", ImmutableArray.Create("T"), false);
        var differentParameters = new ContainingTypeModel("Outer<T>", ImmutableArray.Create("U"), false);
        var differentRecord = new ContainingTypeModel("Outer<T>", ImmutableArray.Create("T"), true);

        // Act / Assert
        model.Name.Should().Be("Outer<T>");
        model.TypeParameters.Should().Equal("T");
        model.IsRecord.Should().BeFalse();

        model.Equals(same).Should().BeTrue();
        model.Equals(differentName).Should().BeFalse();
        model.Equals(differentParameters).Should().BeFalse();
        model.Equals(differentRecord).Should().BeFalse();

        model.Equals((object)same).Should().BeTrue();
        model.Equals("not a model").Should().BeFalse();
        model.Equals(null).Should().BeFalse();

        model.GetHashCode().Should().Be(same.GetHashCode());
        model.GetHashCode().Should().NotBe(differentRecord.GetHashCode());
    }

    /// <summary>
    /// Verifies that diagnostic models compare and hash by value.
    /// </summary>
    [Fact]
    public void DiagnosticModel_Equality_ShouldBeValueBased()
    {
        // Arrange
        var model = new DiagnosticModel(Diagnostics.NotPartial, TestLocation);
        var same = new DiagnosticModel(Diagnostics.NotPartial, TestLocation);
        var differentDescriptor = new DiagnosticModel(Diagnostics.UnsupportedType, TestLocation);
        var differentLocation = new DiagnosticModel(
            Diagnostics.NotPartial,
            CSharpSyntaxTree.ParseText("class D { }").GetRoot().GetLocation());

        // Act / Assert
        model.Descriptor.Should().BeSameAs(Diagnostics.NotPartial);
        model.Location.Should().BeSameAs(TestLocation);

        model.Equals(same).Should().BeTrue();
        model.Equals(differentDescriptor).Should().BeFalse();
        model.Equals(differentLocation).Should().BeFalse();

        model.Equals((object)same).Should().BeTrue();
        model.Equals("not a model").Should().BeFalse();
        model.Equals(null).Should().BeFalse();

        model.GetHashCode().Should().Be(same.GetHashCode());
    }

    /// <summary>
    /// Verifies that a source-generation model exposes all of its parts.
    /// </summary>
    [Fact]
    public void RequestModel_Create_ShouldDescribeSourceGeneration()
    {
        // Act
        var model = RequestModel.Create(
            ParameterKind.Query,
            "Sample",
            ImmutableArray.Create(new ContainingTypeModel("Outer", ImmutableArray<string>.Empty, false)),
            "Query",
            ImmutableArray.Create("T"),
            true,
            ImmutableArray.Create(new PropertyModel("Id", PropertyKind.Scalar, null)));

        // Assert
        model.ParameterKind.Should().Be(ParameterKind.Query);
        model.Namespace.Should().Be("Sample");
        model.ContainingTypes.Should().ContainSingle().Which.Name.Should().Be("Outer");
        model.TypeName.Should().Be("Query");
        model.TypeParameters.Should().Equal("T");
        model.IsRecord.Should().BeTrue();
        model.Properties.Should().ContainSingle().Which.ParameterName.Should().Be("Id");
        model.Diagnostic.Should().BeNull();
        model.IsDiagnostic.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that a diagnostic model carries the diagnostic details and no source parts.
    /// </summary>
    [Fact]
    public void RequestModel_CreateDiagnostic_ShouldDescribeDiagnostic()
    {
        // Act
        var model = RequestModel.CreateDiagnostic(
            ParameterKind.Header,
            Diagnostics.UnsupportedType,
            TestLocation,
            "Unsupported");

        // Assert
        model.ParameterKind.Should().Be(ParameterKind.Header);
        model.Namespace.Should().BeNull();
        model.ContainingTypes.IsDefaultOrEmpty.Should().BeTrue();
        model.TypeName.Should().Be("Unsupported");
        model.TypeParameters.IsDefaultOrEmpty.Should().BeTrue();
        model.IsRecord.Should().BeFalse();
        model.Properties.IsDefaultOrEmpty.Should().BeTrue();
        model.IsDiagnostic.Should().BeTrue();
        model.Diagnostic!.Value.Descriptor.Should().BeSameAs(Diagnostics.UnsupportedType);
    }

    /// <summary>
    /// Verifies that request models compare and hash by value.
    /// </summary>
    [Fact]
    public void RequestModel_Equality_ShouldBeValueBased()
    {
        // Arrange
        var model = RequestModel.Create(
            ParameterKind.Query,
            "Sample",
            ImmutableArray<ContainingTypeModel>.Empty,
            "Query",
            ImmutableArray<string>.Empty,
            false,
            ImmutableArray.Create(new PropertyModel("Id", PropertyKind.Scalar, null)));
        var same = RequestModel.Create(
            ParameterKind.Query,
            "Sample",
            ImmutableArray<ContainingTypeModel>.Empty,
            "Query",
            ImmutableArray<string>.Empty,
            false,
            ImmutableArray.Create(new PropertyModel("Id", PropertyKind.Scalar, null)));
        var different = RequestModel.Create(
            ParameterKind.Header,
            "Sample",
            ImmutableArray<ContainingTypeModel>.Empty,
            "Query",
            ImmutableArray<string>.Empty,
            false,
            ImmutableArray.Create(new PropertyModel("Id", PropertyKind.Scalar, null)));
        var diagnostic = RequestModel.CreateDiagnostic(
            ParameterKind.Query,
            Diagnostics.NotPartial,
            TestLocation,
            "Query");
        var sameDiagnostic = RequestModel.CreateDiagnostic(
            ParameterKind.Query,
            Diagnostics.NotPartial,
            TestLocation,
            "Query");
        var recordModel = RequestModel.Create(
            ParameterKind.Query,
            "Sample",
            ImmutableArray<ContainingTypeModel>.Empty,
            "Query",
            ImmutableArray<string>.Empty,
            true,
            ImmutableArray<PropertyModel>.Empty);
        var sameRecordModel = RequestModel.Create(
            ParameterKind.Query,
            "Sample",
            ImmutableArray<ContainingTypeModel>.Empty,
            "Query",
            ImmutableArray<string>.Empty,
            true,
            ImmutableArray<PropertyModel>.Empty);

        // Act / Assert
        model.Equals(same).Should().BeTrue();
        model.Equals(different).Should().BeFalse();
        model.Equals(diagnostic).Should().BeFalse();
        diagnostic.Equals(sameDiagnostic).Should().BeTrue();

        model.Equals((object)same).Should().BeTrue();
        model.Equals("not a model").Should().BeFalse();
        model.Equals(null).Should().BeFalse();

        model.GetHashCode().Should().Be(same.GetHashCode());
        model.GetHashCode().Should().NotBe(different.GetHashCode());
        model.GetHashCode().Should().NotBe(diagnostic.GetHashCode());
        diagnostic.GetHashCode().Should().Be(sameDiagnostic.GetHashCode());
        recordModel.GetHashCode().Should().Be(sameRecordModel.GetHashCode());
        recordModel.GetHashCode().Should().NotBe(model.GetHashCode());
    }
}
