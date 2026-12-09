using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Validators;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.SchemaTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.SchemaTransformers;

/// <summary>
/// Contains unit tests for the <see cref="FluentValidationSchemaTransformer"/> class.
/// </summary>
public class FluentValidationSchemaTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithoutValidator_ShouldDoNothing()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        var transformer = new FluentValidationSchemaTransformer(provider);
        OpenApiSchema schema = CreateSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(TestModel)), default);

        // Assert
        schema.Required.Should().BeNull();
        ((OpenApiSchema)schema.Properties!["name"]).MinLength.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithValidator_ShouldApplyValidationRules()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<TestModel>, TestModelValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        OpenApiSchema schema = CreateSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(TestModel)), default);

        // Assert
        schema.Required.Should().NotBeNull();
        schema.Required.Should().Contain("name");
        schema.Required.Should().Contain("required");

        var code = (OpenApiSchema)schema.Properties!["code"];
        code.MinLength.Should().Be(2);
        code.MaxLength.Should().Be(5);

        ((OpenApiSchema)schema.Properties["slug"]).Pattern.Should().Be(@"^[a-z]+$");

        var score = (OpenApiSchema)schema.Properties["score"];
        score.Minimum.Should().Be("1");
        score.Maximum.Should().Be("10");
        score.ExclusiveMinimum.Should().BeNull();
        score.ExclusiveMaximum.Should().BeNull();

        var exclusiveScore = (OpenApiSchema)schema.Properties["exclusiveScore"];
        exclusiveScore.Minimum.Should().BeNull();
        exclusiveScore.Maximum.Should().BeNull();
        exclusiveScore.ExclusiveMinimum.Should().Be("1");
        exclusiveScore.ExclusiveMaximum.Should().Be("10");

        var greaterThan = (OpenApiSchema)schema.Properties["greaterThan"];
        greaterThan.Minimum.Should().BeNull();
        greaterThan.ExclusiveMinimum.Should().Be("0");

        var greaterOrEqual = (OpenApiSchema)schema.Properties["greaterOrEqual"];
        greaterOrEqual.Minimum.Should().Be("2");
        greaterOrEqual.ExclusiveMinimum.Should().BeNull();

        var lessThan = (OpenApiSchema)schema.Properties["lessThan"];
        lessThan.Maximum.Should().BeNull();
        lessThan.ExclusiveMaximum.Should().Be("100");

        var lessOrEqual = (OpenApiSchema)schema.Properties["lessOrEqual"];
        lessOrEqual.Maximum.Should().Be("50");
        lessOrEqual.ExclusiveMaximum.Should().BeNull();

        ((OpenApiSchema)schema.Properties["email"]).Format.Should().Be("email");
        ((OpenApiSchema)schema.Properties["card"]).Format.Should().Be("credit-card");

        ((OpenApiSchema)schema.Properties["minLength"]).MinLength.Should().Be(3);
        ((OpenApiSchema)schema.Properties["maxLength"]).MaxLength.Should().Be(8);

        ((OpenApiSchema)schema.Properties["other"]).MinLength.Should().BeNull();
        ((OpenApiSchema)schema.Properties["textBetween"]).Minimum.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WhenSerialized_ShouldEmitInclusiveAndExclusiveBounds()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<TestModel>, TestModelValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        OpenApiSchema schema = CreateSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(TestModel)), default);

        // Assert
        JsonObject inclusive = SerializeAsJson((OpenApiSchema)schema.Properties!["score"]);
        inclusive["minimum"]!.GetValue<int>().Should().Be(1);
        inclusive["maximum"]!.GetValue<int>().Should().Be(10);
        inclusive.ContainsKey("exclusiveMinimum").Should().BeFalse();
        inclusive.ContainsKey("exclusiveMaximum").Should().BeFalse();

        JsonObject exclusive = SerializeAsJson((OpenApiSchema)schema.Properties["exclusiveScore"]);
        exclusive["exclusiveMinimum"]!.GetValue<int>().Should().Be(1);
        exclusive["exclusiveMaximum"]!.GetValue<int>().Should().Be(10);
        exclusive.ContainsKey("minimum").Should().BeFalse();
        exclusive.ContainsKey("maximum").Should().BeFalse();
    }

    [Fact]
    public async Task TransformAsync_WithoutSchemaProperties_ShouldDoNothing()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<TestModel>, TestModelValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        var schema = new OpenApiSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(TestModel)), default);

        // Assert
        schema.Required.Should().BeNull();
        schema.Properties.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithBetweenConversionError_ShouldIgnoreRule()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<BrokenRulesModel>, BrokenBetweenValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        var schema = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["score"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
            },
        };

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(BrokenRulesModel)), default);

        // Assert
        var score = (OpenApiSchema)schema.Properties["score"];
        score.Minimum.Should().BeNull();
        score.Maximum.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithComparisonConversionError_ShouldIgnoreRule()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<BrokenRulesModel>, BrokenComparisonValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        var schema = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["score"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
            },
        };

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(BrokenRulesModel)), default);

        // Assert
        var score = (OpenApiSchema)schema.Properties["score"];
        score.Minimum.Should().BeNull();
        score.Maximum.Should().BeNull();
    }

    private static JsonObject SerializeAsJson(OpenApiSchema schema)
    {
        var output = new StringBuilder();
        using var textWriter = new StringWriter(output);
        var writer = new OpenApiJsonWriter(textWriter);
        schema.SerializeAsV31(writer);
        return JsonNode.Parse(output.ToString())!.AsObject();
    }

    private static OpenApiSchema CreateSchema()
    {
        return new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["name"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["required"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["code"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["slug"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["score"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["exclusiveScore"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["greaterThan"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["greaterOrEqual"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["lessThan"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["lessOrEqual"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
                ["email"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["card"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["minLength"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["maxLength"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["other"] = new OpenApiSchema { Type = JsonSchemaType.String },
                ["textBetween"] = new OpenApiSchema { Type = JsonSchemaType.String },
            },
        };
    }

    /// <summary>
    /// A model whose validator covers the supported FluentValidation rule types.
    /// </summary>
    public class TestModel
    {
        public string? Name { get; set; }

        public string? Required { get; set; }

        public string? Code { get; set; }

        public string? Slug { get; set; }

        public int Score { get; set; }

        public int ExclusiveScore { get; set; }

        public int GreaterThan { get; set; }

        public int GreaterOrEqual { get; set; }

        public int LessThan { get; set; }

        public int LessOrEqual { get; set; }

        public string? Email { get; set; }

        public string? Card { get; set; }

        public string? MinLength { get; set; }

        public string? MaxLength { get; set; }

        public string? Other { get; set; }

        public string? TextBetween { get; set; }

        public string? Hidden { get; set; }
    }

    public class TestModelValidator : AbstractValidator<TestModel>
    {
        public TestModelValidator()
        {
            RuleFor(model => model.Name).NotEmpty();
            RuleFor(model => model.Required).NotNull();
            RuleFor(model => model.Code).Length(2, 5);
            RuleFor(model => model.Slug).Matches(@"^[a-z]+$");
            RuleFor(model => model.Score).InclusiveBetween(1, 10);
            RuleFor(model => model.ExclusiveScore).ExclusiveBetween(1, 10);
            RuleFor(model => model.GreaterThan).GreaterThan(0);
            RuleFor(model => model.GreaterOrEqual).GreaterThanOrEqualTo(2);
            RuleFor(model => model.LessThan).LessThan(100);
            RuleFor(model => model.LessOrEqual).LessThanOrEqualTo(50);
            RuleFor(model => model.Email).EmailAddress();
            RuleFor(model => model.Card).CreditCard();
            RuleFor(model => model.MinLength).MinimumLength(3);
            RuleFor(model => model.MaxLength).MaximumLength(8);
            RuleFor(model => model.Other).Must(value => true);
            RuleFor(model => model.TextBetween).InclusiveBetween("a", "z");
            RuleFor(model => model.Hidden).NotEmpty();
        }
    }

    /// <summary>
    /// A model used to exercise validators whose values cannot be converted to numbers.
    /// </summary>
    public class BrokenRulesModel
    {
        public int Score { get; set; }
    }

    public sealed class BrokenBetweenValidator : AbstractValidator<BrokenRulesModel>
    {
        public BrokenBetweenValidator()
        {
            RuleFor(model => model.Score).SetValidator(new ThrowingBetweenValidator());
        }
    }

    public sealed class BrokenComparisonValidator : AbstractValidator<BrokenRulesModel>
    {
        public BrokenComparisonValidator()
        {
            RuleFor(model => model.Score).SetValidator(new ThrowingComparisonValidator());
        }
    }

    private sealed class ThrowingBetweenValidator : IPropertyValidator<BrokenRulesModel, int>, IBetweenValidator
    {
        public object From => "not-a-number";

        public object To => "also-not-a-number";

        public string Name => "ThrowingBetweenValidator";

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;

        public bool IsValid(ValidationContext<BrokenRulesModel> context, int value) => true;
    }

    private sealed class ThrowingComparisonValidator : IPropertyValidator<BrokenRulesModel, int>, IComparisonValidator
    {
        public Comparison Comparison => Comparison.GreaterThan;

        public System.Reflection.MemberInfo? MemberToCompare => null;

        public object? ValueToCompare => "not-a-number";

        public string Name => "ThrowingComparisonValidator";

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;

        public bool IsValid(ValidationContext<BrokenRulesModel> context, int value) => true;
    }
}
