using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Internal;
using FluentValidation.Results;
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

    [Fact]
    public async Task TransformAsync_WhenDescriptorHasNoRulesForMember_ShouldSkipProperty()
    {
        // Arrange
        var validator = new StubValidator(new StubDescriptor(_ => null));
        var transformer = new FluentValidationSchemaTransformer(new FixedServiceProvider(validator));
        OpenApiSchema schema = CreateSinglePropertySchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(StubModel)), default);

        // Assert
        schema.Required.Should().BeNull();
        ((OpenApiSchema)schema.Properties!["code"]).MinLength.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WhenRuleHasNullComponents_ShouldSkipRule()
    {
        // Arrange
        var validator = new StubValidator(new StubDescriptor(_ => [new StubRule(null)]));
        var transformer = new FluentValidationSchemaTransformer(new FixedServiceProvider(validator));
        OpenApiSchema schema = CreateSinglePropertySchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(StubModel)), default);

        // Assert
        schema.Required.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WhenRuleContainsNullComponent_ShouldSkipComponent()
    {
        // Arrange
        var validator = new StubValidator(new StubDescriptor(_ => [new StubRule([null!])]));
        var transformer = new FluentValidationSchemaTransformer(new FixedServiceProvider(validator));
        OpenApiSchema schema = CreateSinglePropertySchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(StubModel)), default);

        // Assert
        schema.Required.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithCustomMinimumLengthValidator_ShouldUseMinProperty()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMinimumLengthWithMinValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MinLength.Should().Be(4);
    }

    [Fact]
    public async Task TransformAsync_WithCustomMinimumLengthValidator_ShouldFallBackToLengthProperty()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMinimumLengthWithLengthValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MinLength.Should().Be(6);
    }

    [Fact]
    public async Task TransformAsync_WithCustomMinimumLengthValidatorWithoutLengthProperties_ShouldDoNothing()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMinimumLengthWithoutLengthValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MinLength.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithCustomMaximumLengthValidator_ShouldUseMaxProperty()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMaximumLengthWithMaxValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MaxLength.Should().Be(7);
    }

    [Fact]
    public async Task TransformAsync_WithCustomMaximumLengthValidator_ShouldFallBackToLengthProperty()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMaximumLengthWithLengthValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MaxLength.Should().Be(9);
    }

    [Fact]
    public async Task TransformAsync_WithCustomMaximumLengthValidatorWithoutLengthProperties_ShouldDoNothing()
    {
        // Arrange & Act
        OpenApiSchema schema = await TransformWithValidator(new CustomMaximumLengthWithoutLengthValidator());

        // Assert
        ((OpenApiSchema)schema.Properties!["code"]).MaxLength.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithLowercasePropertyName_ShouldLookUpNameWithoutCasingIt()
    {
        // Arrange
        Type modelType = new { lowerValue = 1 }.GetType();
        var validator = new StubValidator(new StubDescriptor(_ => null));
        var transformer = new FluentValidationSchemaTransformer(new FixedServiceProvider(validator));
        var schema = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["lowerValue"] = new OpenApiSchema { Type = JsonSchemaType.Integer },
            },
        };

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(modelType), default);

        // Assert
        schema.Required.Should().BeNull();
        ((OpenApiSchema)schema.Properties["lowerValue"]).Minimum.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithComparisonValidatorWithoutValue_ShouldIgnoreRule()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<BrokenRulesModel>, NullComparisonRuleValidator>());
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
        score.ExclusiveMinimum.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithComparisonValidatorOnNonNumericSchema_ShouldIgnoreRule()
    {
        // Arrange
        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider(services => services.AddSingleton<IValidator<BrokenRulesModel>, BrokenComparisonValidator>());
        var transformer = new FluentValidationSchemaTransformer(provider);
        var schema = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["score"] = new OpenApiSchema { Type = JsonSchemaType.String },
            },
        };

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(BrokenRulesModel)), default);

        // Assert
        var score = (OpenApiSchema)schema.Properties["score"];
        score.Minimum.Should().BeNull();
        score.ExclusiveMinimum.Should().BeNull();
        score.Maximum.Should().BeNull();
        score.ExclusiveMaximum.Should().BeNull();
    }

    private static OpenApiSchema CreateSinglePropertySchema()
    {
        return new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["code"] = new OpenApiSchema { Type = JsonSchemaType.String },
            },
        };
    }

    private static async Task<OpenApiSchema> TransformWithValidator(IPropertyValidator propertyValidator)
    {
        var validator = new StubValidator(new StubDescriptor(_ => [new StubRule([new StubComponent(propertyValidator)])]));
        var transformer = new FluentValidationSchemaTransformer(new FixedServiceProvider(validator));
        OpenApiSchema schema = CreateSinglePropertySchema();

        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(StubModel)), default);

        return schema;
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

    public sealed class NullComparisonRuleValidator : AbstractValidator<BrokenRulesModel>
    {
        public NullComparisonRuleValidator()
        {
            RuleFor(model => model.Score).SetValidator(new NullValueComparisonValidator());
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

    private sealed class NullValueComparisonValidator : IPropertyValidator<BrokenRulesModel, int>, IComparisonValidator
    {
        public Comparison Comparison => Comparison.GreaterThan;

        public System.Reflection.MemberInfo? MemberToCompare => null;

        public object? ValueToCompare => null;

        public string Name => nameof(NullValueComparisonValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;

        public bool IsValid(ValidationContext<BrokenRulesModel> context, int value) => true;
    }

    /// <summary>
    /// A model used to exercise the stubbed descriptor paths.
    /// </summary>
    public class StubModel
    {
        public string? Code { get; set; }
    }

    private sealed class FixedServiceProvider(object service) : IServiceProvider
    {
        public object GetService(Type serviceType) => service;
    }

    private sealed class StubValidator(IValidatorDescriptor descriptor) : IValidator
    {
        public ValidationResult Validate(FluentValidation.IValidationContext context) => new();

        public Task<ValidationResult> ValidateAsync(FluentValidation.IValidationContext context, CancellationToken cancellation = default)
            => Task.FromResult(new ValidationResult());

        public IValidatorDescriptor CreateDescriptor() => descriptor;

        public bool CanValidateInstancesOfType(Type type) => true;
    }

    private sealed class StubDescriptor(Func<string, IEnumerable<IValidationRule>?> resolve) : IValidatorDescriptor
    {
        public IEnumerable<IValidationRule> Rules => [];

        public string GetName(string property) => property;

        public ILookup<string, (IPropertyValidator Validator, IRuleComponent Options)> GetMembersWithValidators()
            => Array.Empty<(IPropertyValidator, IRuleComponent)>().ToLookup(_ => string.Empty);

        public IEnumerable<(IPropertyValidator Validator, IRuleComponent Options)> GetValidatorsForMember(string name) => [];

        public IEnumerable<IValidationRule> GetRulesForMember(string name) => resolve(name)!;
    }

    private sealed class StubRule(IEnumerable<IRuleComponent>? components) : IValidationRule
    {
        public IEnumerable<IRuleComponent> Components => components!;

        public string[] RuleSets { get; set; } = [];

        public string PropertyName { get; set; } = string.Empty;

        public MemberInfo Member => null!;

        public Type TypeToValidate => typeof(object);

        public bool HasCondition => false;

        public bool HasAsyncCondition => false;

        public LambdaExpression Expression => null!;

        public IEnumerable<IValidationRule> DependentRules => [];

        public string GetDisplayName(FluentValidation.IValidationContext context) => PropertyName;

        public void SetDisplayName(string name)
        {
        }
    }

    private sealed class StubComponent(IPropertyValidator? validator) : IRuleComponent
    {
        public bool HasCondition => false;

        public bool HasAsyncCondition => false;

        public IPropertyValidator Validator => validator!;

        public string ErrorCode => string.Empty;

        public string GetUnformattedErrorMessage() => string.Empty;
    }

    private sealed class CustomMinimumLengthWithMinValidator : IPropertyValidator
    {
        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Read via reflection by the transformer.")]
        public int Min => 4;

        public string Name => nameof(CustomMinimumLengthWithMinValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }

    private sealed class CustomMinimumLengthWithLengthValidator : IPropertyValidator
    {
        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Read via reflection by the transformer.")]
        public int Length => 6;

        public string Name => nameof(CustomMinimumLengthWithLengthValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }

    private sealed class CustomMinimumLengthWithoutLengthValidator : IPropertyValidator
    {
        public string Name => nameof(CustomMinimumLengthWithoutLengthValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }

    private sealed class CustomMaximumLengthWithMaxValidator : IPropertyValidator
    {
        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Read via reflection by the transformer.")]
        public int Max => 7;

        public string Name => nameof(CustomMaximumLengthWithMaxValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }

    private sealed class CustomMaximumLengthWithLengthValidator : IPropertyValidator
    {
        [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Read via reflection by the transformer.")]
        public int Length => 9;

        public string Name => nameof(CustomMaximumLengthWithLengthValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }

    private sealed class CustomMaximumLengthWithoutLengthValidator : IPropertyValidator
    {
        public string Name => nameof(CustomMaximumLengthWithoutLengthValidator);

        public string GetDefaultMessageTemplate(string errorCode) => string.Empty;
    }
}
