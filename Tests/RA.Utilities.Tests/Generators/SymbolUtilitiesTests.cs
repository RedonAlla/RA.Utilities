using System.Linq;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using RA.Utilities.Feature.Generators;

namespace RA.Utilities.Tests.Generators;

/// <summary>
/// Contains coverage tests for <see cref="SymbolUtilities"/>.
/// </summary>
public class SymbolUtilitiesTests
{
    private const string Source = """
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
            }

            internal sealed class Internal
            {
            }

            file sealed class FileLocal
            {
            }
        }

        public class GlobalType
        {
        }
        """;

    private static readonly Compilation TestCompilation =
        GeneratorTestHost.RunMediatorGenerator([Source]).OutputCompilation;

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
            GetType("RA.Utilities.Feature.Abstractions.IRequest")).Should().BeFalse();
    }

    private static INamedTypeSymbol GetType(string metadataName) =>
        TestCompilation.GetTypeByMetadataName(metadataName)!;

    private static INamedTypeSymbol GetFileLocalType() =>
        TestCompilation.GetSymbolsWithName(static name => name == "FileLocal", SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Single();
}
