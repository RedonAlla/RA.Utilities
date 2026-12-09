using System.Linq;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RA.Utilities.Dispatcher.Generators;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for <see cref="SymbolUtilities"/>.
/// </summary>
public class SymbolUtilitiesTests
{
    private const string Source = """
        using RA.Utilities.Dispatcher.Attributes;

        namespace Outer
        {
            public class Container
            {
                public class Nested
                {
                }

                private class PrivateNested
                {
                }

                [PipelineBehaviorOrder(7)]
                public sealed class Ordered
                {
                }
            }

            internal sealed class Internal
            {
            }

            file sealed class FileLocal
            {
            }

            public sealed class Plain
            {
            }

            [System.Obsolete]
            public sealed class ObsoleteType
            {
            }

            [System.Obsolete("legacy")]
            public sealed class ObsoleteWithMessageType
            {
            }
        }

        public class GlobalType
        {
        }
        """;

    private static readonly CSharpCompilation TestCompilation =
        DispatcherGeneratorTestHost.CreateCompilation([Source], assemblyName: "RA.Utilities.Dispatcher.Tests.Symbols");

    [Fact]
    public void GetFullyQualifiedName_IncludesNamespaceAndContainingTypes()
    {
        // Assert
        SymbolUtilities.GetFullyQualifiedName(GetType("Outer.Container+Nested"))
            .Should().Be("global::Outer.Container.Nested");
        SymbolUtilities.GetFullyQualifiedName(GetType("GlobalType"))
            .Should().Be("global::GlobalType");
    }

    [Fact]
    public void IsAccessibleToGeneratedCode_RequiresPublicOrInternalAndNoFileLocal()
    {
        // Assert
        SymbolUtilities.IsAccessibleToGeneratedCode(GetType("Outer.Container+Nested")).Should().BeTrue();
        SymbolUtilities.IsAccessibleToGeneratedCode(GetType("Outer.Internal")).Should().BeTrue();
        SymbolUtilities.IsAccessibleToGeneratedCode(GetType("Outer.Container+PrivateNested")).Should().BeFalse();
        SymbolUtilities.IsAccessibleToGeneratedCode(GetFileLocalType()).Should().BeFalse();
    }

    [Fact]
    public void IsPubliclyAccessible_RequiresPublicTypes()
    {
        // Assert
        SymbolUtilities.IsPubliclyAccessible(GetType("Outer.Container+Nested")).Should().BeTrue();
        SymbolUtilities.IsPubliclyAccessible(GetType("GlobalType")).Should().BeTrue();
        SymbolUtilities.IsPubliclyAccessible(GetType("Outer.Internal")).Should().BeFalse();
        SymbolUtilities.IsPubliclyAccessible(GetType("Outer.Container+PrivateNested")).Should().BeFalse();
    }

    [Fact]
    public void IsDeclaredInCurrentCompilation_DistinguishesSourceAndMetadata()
    {
        // Assert
        SymbolUtilities.IsDeclaredInCurrentCompilation(GetType("Outer.Container+Nested")).Should().BeTrue();
        SymbolUtilities.IsDeclaredInCurrentCompilation(
            GetType("RA.Utilities.Dispatcher.Abstractions.IDispatcher")).Should().BeFalse();
    }

    [Fact]
    public void GetPipelineBehaviorOrder_ReadsAttributeOrReturnsZero()
    {
        // Arrange
        INamedTypeSymbol? attribute =
            TestCompilation.GetTypeByMetadataName("RA.Utilities.Dispatcher.Attributes.PipelineBehaviorOrderAttribute");

        // Assert
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.Container+Ordered"), attribute).Should().Be(7);
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.Plain"), attribute).Should().Be(0);
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.ObsoleteType"), attribute).Should().Be(0);
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.ObsoleteWithMessageType"), attribute).Should().Be(0);
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.Container+Ordered"), null).Should().Be(0);
    }

    [Fact]
    public void GetPipelineBehaviorOrder_WithMatchingAttributeOfDifferentShape_ReturnsZero()
    {
        // Arrange
        INamedTypeSymbol? obsoleteAttribute =
            TestCompilation.GetTypeByMetadataName("System.ObsoleteAttribute");

        // Assert
        // Same attribute class with no constructor arguments, then with a single non-int argument:
        // both fail the shape checks even though the attribute class matches.
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.ObsoleteType"), obsoleteAttribute).Should().Be(0);
        SymbolUtilities.GetPipelineBehaviorOrder(GetType("Outer.ObsoleteWithMessageType"), obsoleteAttribute).Should().Be(0);
    }

    private static INamedTypeSymbol GetType(string metadataName) =>
        TestCompilation.GetTypeByMetadataName(metadataName)!;

    private static INamedTypeSymbol GetFileLocalType() =>
        TestCompilation.GetSymbolsWithName(static name => name == "FileLocal", SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Single();
}
