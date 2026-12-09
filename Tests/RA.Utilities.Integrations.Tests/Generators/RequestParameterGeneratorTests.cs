using System.Collections.Immutable;
using System.Linq;
using FluentAssertions;
using Microsoft.CodeAnalysis;
using RA.Utilities.Integrations.Generators;

namespace RA.Utilities.Integrations.Tests.Generators;

/// <summary>
/// Contains unit tests for the <see cref="RequestParameterGenerator"/> incremental source generator.
/// </summary>
public class RequestParameterGeneratorTests
{
    /// <summary>
    /// Verifies that a <c>[QueryParameters]</c> class gets a generated partial part implementing
    /// <see cref="RA.Utilities.Integrations.Abstractions.IQueryStringRequest"/> that maps its properties.
    /// </summary>
    [Fact]
    public void QueryParameters_ShouldGeneratePartialImplementingIQueryStringRequest()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class GetProductsQuery
            {
                public int? CategoryId { get; set; }
                public string? Search { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().ContainSingle()
            .Which.HintName.Should().Be("Sample.GetProductsQuery.QueryParameters.g.cs");

        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();

        generatedSource.Should().Contain("partial class GetProductsQuery : global::RA.Utilities.Integrations.Abstractions.IQueryStringRequest");
        generatedSource.Should().Contain("public global::RA.Utilities.Integrations.Models.QueryParams QueryStringValues()");
        generatedSource.Should().Contain("values.Add(\"CategoryId\", categoryIdValue);");
        generatedSource.Should().Contain("values.Add(\"Search\", searchValue);");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that a <c>[HeaderParameters]</c> class gets a generated partial part implementing
    /// <see cref="RA.Utilities.Integrations.Abstractions.IHeaderRequest"/> that maps its properties.
    /// </summary>
    [Fact]
    public void HeaderParameters_ShouldGeneratePartialImplementingIHeaderRequest()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.HeaderParametersAttribute]
            public partial class RequestHeaders
            {
                public string? XCorrelationId { get; set; }

                [RA.Utilities.Integrations.Attributes.HeaderParameterNameAttribute("x-request-id")]
                public string? TraceIdentifier { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().ContainSingle()
            .Which.HintName.Should().Be("Sample.RequestHeaders.HeaderParameters.g.cs");

        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();

        generatedSource.Should().Contain("partial class RequestHeaders : global::RA.Utilities.Integrations.Abstractions.IHeaderRequest");
        generatedSource.Should().Contain("public global::System.Collections.Generic.Dictionary<string, string> ToHeaders()");
        generatedSource.Should().Contain("values[\"XCorrelationId\"] = xCorrelationIdValue;");
        generatedSource.Should().Contain("values[\"x-request-id\"] = traceIdentifierValue;");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that a marked class that is not partial is reported with the RPIG001 diagnostic
    /// instead of producing broken generated code.
    /// </summary>
    [Fact]
    public void NonPartialClass_ShouldReportDiagnostic()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public class GetProductsQuery
            {
                public int? CategoryId { get; set; }
            }
            """;

        // Act
        (Compilation _, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().BeEmpty();

        ImmutableArray<Diagnostic> diagnostics = runResult.Results[0].Diagnostics;
        diagnostics.Should().ContainSingle()
            .Which.Id.Should().Be("RPIG001");
    }

    /// <summary>
    /// Verifies that a class that already implements the interface is left untouched.
    /// </summary>
    [Fact]
    public void ClassAlreadyImplementingInterface_ShouldBeSkipped()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class HandWrittenQuery : RA.Utilities.Integrations.Abstractions.IQueryStringRequest
            {
                public RA.Utilities.Integrations.Models.QueryParams QueryStringValues() => new();
            }
            """;

        // Act
        (Compilation _, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that a generic record and nested classes are supported.
    /// </summary>
    [Fact]
    public void GenericRecordAndNestedClasses_ShouldGenerateValidCode()
    {
        // Arrange
        const string source = """
            namespace Sample;

            public partial class RequestModels
            {
                [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
                public partial record PagedQuery<T>(int Page) where T : class;
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();

        generatedSource.Should().Contain("partial class RequestModels");
        generatedSource.Should().Contain("partial record PagedQuery<T> : global::RA.Utilities.Integrations.Abstractions.IQueryStringRequest");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that a class in the global namespace gets a hint name without a namespace prefix
    /// and a generated declaration without a namespace block.
    /// </summary>
    [Fact]
    public void GlobalNamespaceClass_ShouldGenerateWithoutNamespace()
    {
        // Arrange
        const string source = """
            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class GlobalQuery
            {
                public int Page { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().ContainSingle()
            .Which.HintName.Should().Be("GlobalQuery.QueryParameters.g.cs");

        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().NotContain("namespace ");
        generatedSource.Should().Contain("values.Add(\"Page\", pageValue);");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that name overrides with empty or whitespace values, and unrelated property
    /// attributes, fall back to the property name.
    /// </summary>
    [Fact]
    public void InvalidNameOverrides_ShouldFallBackToPropertyName()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class InvalidOverridesQuery
            {
                [RA.Utilities.Integrations.Attributes.QueryParameterNameAttribute("")]
                public string? Empty { get; set; }

                [RA.Utilities.Integrations.Attributes.QueryParameterNameAttribute("   ")]
                public string? Whitespace { get; set; }

                [System.Obsolete]
                public string? Legacy { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("values.Add(\"Empty\", emptyValue);");
        generatedSource.Should().Contain("values.Add(\"Whitespace\", whitespaceValue);");
        generatedSource.Should().Contain("values.Add(\"Legacy\", legacyValue);");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that a parameterless name-override attribute usage is ignored and falls back
    /// to the property name.
    /// </summary>
    [Fact]
    public void ParameterlessNameOverrideAttribute_ShouldBeIgnored()
    {
        // Arrange
        const string attributeSources = """
            namespace RA.Utilities.Integrations.Attributes
            {
                [System.AttributeUsage(System.AttributeTargets.Class)]
                public sealed class QueryParametersAttribute : System.Attribute
                {
                }

                [System.AttributeUsage(System.AttributeTargets.Property)]
                public sealed class QueryParameterNameAttribute : System.Attribute
                {
                    public QueryParameterNameAttribute()
                    {
                    }

                    public QueryParameterNameAttribute(string name) => Name = name;

                    public string? Name { get; }
                }
            }
            """;
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class ParameterlessOverrideQuery
            {
                [RA.Utilities.Integrations.Attributes.QueryParameterNameAttribute]
                public string? Value { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            attributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("values.Add(\"Value\", valueValue);");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that an override attribute type that cannot be resolved is still matched by its
    /// written name, so the override is applied.
    /// </summary>
    [Fact]
    public void UnresolvedNameOverrideAttribute_ShouldStillApplyOverride()
    {
        // Arrange
        const string attributeSources = """
            namespace RA.Utilities.Integrations.Attributes
            {
                [System.AttributeUsage(System.AttributeTargets.Class)]
                public sealed class QueryParametersAttribute : System.Attribute
                {
                }
            }
            """;
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class UnresolvedOverrideQuery
            {
                [RA.Utilities.Integrations.Attributes.QueryParameterNameAttribute("missing")]
                public string? Value { get; set; }
            }
            """;

        // Act
        (Compilation _, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            attributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("values.Add(\"missing\", valueValue);");
    }

    /// <summary>
    /// Verifies that properties named after C# keywords are escaped in the generated code.
    /// </summary>
    [Fact]
    public void KeywordPropertyNames_ShouldBeEscaped()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class KeywordQuery
            {
                public string? @class { get; set; }
                public string? @record { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("FormatQueryParameterValue(this.@class)");
        generatedSource.Should().Contain("values.Add(\"class\", classValue);");
        generatedSource.Should().Contain("FormatQueryParameterValue(this.@record)");
        generatedSource.Should().Contain("values.Add(\"record\", recordValue);");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that properties typed as the collection contracts themselves (not just types
    /// implementing them) are classified as dictionary and enumerable properties.
    /// </summary>
    [Fact]
    public void DirectlyTypedCollectionContracts_ShouldBeMappedAsCollections()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class CollectionQuery
            {
                public System.Collections.Generic.IReadOnlyDictionary<string, string> Items { get; set; } =
                    new System.Collections.Generic.Dictionary<string, string>();

                public System.Collections.Generic.IDictionary<string, string> Pairs { get; set; } =
                    new System.Collections.Generic.Dictionary<string, string>();

                public System.Collections.Generic.IEnumerable<int> Rows { get; set; } = System.Array.Empty<int>();
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("values.Add(FormatQueryParameterKey(itemsEntry.Key), itemsValue);");
        generatedSource.Should().Contain("values.Add(FormatQueryParameterKey(pairsEntry.Key), pairsValue);");
        generatedSource.Should().Contain("foreach (var rowsItem in rowsSequence)");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that non-generic <see cref="System.Collections.IDictionary"/> properties are
    /// enumerated as <see cref="System.Collections.DictionaryEntry"/> values and that non-generic
    /// enumerable properties are mapped through the object-typed formatter, producing compilable code.
    /// </summary>
    [Fact]
    public void NonGenericCollections_ShouldBeMappedWithDictionaryEntry()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class LegacyQuery
            {
                public System.Collections.IDictionary Filters { get; set; } = new System.Collections.Hashtable();
                public System.Collections.IEnumerable Rows { get; set; } = System.Array.Empty<object>();
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("foreach (global::System.Collections.DictionaryEntry filtersEntry in filtersMap)");
        generatedSource.Should().Contain("values.Add(FormatQueryParameterKey(filtersEntry.Key), filtersValue);");
        generatedSource.Should().Contain("foreach (var rowsItem in rowsSequence)");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that static properties, indexers and non-readable properties are not mapped.
    /// </summary>
    [Fact]
    public void NonReadableMembers_ShouldBeSkipped()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial class SkippedMembersQuery
            {
                public static int Constant { get; set; }

                public int this[int index] => index;

                public string? WriteOnly
                {
                    set { }
                }

                public string? Included { get; set; }
            }
            """;

        // Act
        (Compilation outputCompilation, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        string generatedSource = runResult.Results[0].GeneratedSources[0].SourceText.ToString();
        generatedSource.Should().Contain("values.Add(\"Included\", includedValue);");
        generatedSource.Should().NotContain("Constant");
        generatedSource.Should().NotContain("WriteOnly");
        generatedSource.Should().NotContain("this[");

        outputCompilation.GetDiagnostics().Should().NotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
    }

    /// <summary>
    /// Verifies that a marked record struct passes the syntax predicate but is reported with the
    /// RPIG002 diagnostic because the generator only supports classes and records.
    /// </summary>
    [Fact]
    public void RecordStructWithAttribute_ShouldReportUnsupportedTypeDiagnostic()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial record struct Position(int X);
            """;

        // Act
        (Compilation _, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().BeEmpty();

        ImmutableArray<Diagnostic> diagnostics = runResult.Results[0].Diagnostics;
        diagnostics.Should().ContainSingle()
            .Which.Id.Should().Be("RPIG002");
    }

    /// <summary>
    /// Verifies that the attribute syntax predicate ignores member kinds other than classes and
    /// records, leaving the compilation untouched.
    /// </summary>
    [Fact]
    public void StructWithAttribute_ShouldBeIgnoredByTheSyntaxPredicate()
    {
        // Arrange
        const string source = """
            namespace Sample;

            [RA.Utilities.Integrations.Attributes.QueryParametersAttribute]
            public partial struct NotAClass
            {
                public int Id { get; set; }
            }
            """;

        // Act
        (Compilation _, GeneratorDriverRunResult runResult) = GeneratorTestHost.RunGenerator(
            GeneratorTestHost.AttributeSources,
            source);

        // Assert
        runResult.Results.Should().ContainSingle()
            .Which.GeneratedSources.Should().BeEmpty();
        runResult.Results[0].Diagnostics.Should().BeEmpty();
    }
}
