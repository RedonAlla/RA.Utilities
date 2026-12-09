using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using RA.Utilities.Application.Validation.Extensions;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Application.Validation;

/// <summary>
/// Contains unit tests for the <see cref="CurrencyValidatorExtensions"/> class.
/// </summary>
public class CurrencyValidatorExtensionsTests
{
    // =================================================================
    // Test model and validator
    // =================================================================

    private sealed class CurrencyModel
    {
        public string Currency { get; set; } = string.Empty;
    }

    private sealed class CurrencyValidator : AbstractValidator<CurrencyModel>
    {
        public CurrencyValidator()
        {
            RuleFor(x => x.Currency).MustMatchesCurrencyFormat();
        }
    }

    private sealed class CurrencyValueValidator : AbstractValidator<CurrencyModel>
    {
        public CurrencyValueValidator()
        {
            RuleFor(x => x.Currency).MustBeValidCurrency();
        }
    }

    // =================================================================
    // MustMatchesCurrencyFormat — valid currency codes
    // =================================================================

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustMatchesCurrencyFormat{T}"/> passes
    /// validation for well-formed ISO 4217 currency codes.
    /// </summary>
    [Theory]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("GBP")]
    [InlineData("XAU")]
    public void MustMatchesCurrencyFormat_WithValidCurrency_ShouldPassValidation(string currency)
    {
        // Arrange
        var validator = new CurrencyValidator();
        var model = new CurrencyModel { Currency = currency };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // =================================================================
    // MustMatchesCurrencyFormat — invalid currency codes
    // =================================================================

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustMatchesCurrencyFormat{T}"/> fails
    /// validation with the expected message for malformed currency codes.
    /// </summary>
    [Theory]
    [InlineData("usd")] // lowercase
    [InlineData("Usd")] // mixed case
    [InlineData("US")] // too short
    [InlineData("USDD")] // too long
    [InlineData("U5D")] // contains a digit
    [InlineData("U$D")] // contains a symbol
    [InlineData("US D")] // contains whitespace
    [InlineData("")] // empty
    public void MustMatchesCurrencyFormat_WithInvalidCurrency_ShouldFailValidation(string currency)
    {
        // Arrange
        var validator = new CurrencyValidator();
        var model = new CurrencyModel { Currency = currency };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Be("Currency must be 3 uppercase letters (A-Z).");
    }

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustMatchesCurrencyFormat{T}"/> skips
    /// validation for null values, leaving null handling to explicit requiredness rules.
    /// </summary>
    [Fact]
    public void MustMatchesCurrencyFormat_WithNullCurrency_ShouldPassValidation()
    {
        // Arrange
        var validator = new CurrencyValidator();
        var model = new CurrencyModel { Currency = null! };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // =================================================================
    // MustBeValidCurrency — valid currency values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustBeValidCurrency{T}"/> passes validation
    /// for values the value object accepts, including inputs that only differ by casing or padding.
    /// </summary>
    [Theory]
    [InlineData("USD")]
    [InlineData("eur")]
    [InlineData("  gbp  ")]
    public void MustBeValidCurrency_WithValidCurrency_ShouldPassValidation(string currency)
    {
        // Arrange
        var validator = new CurrencyValueValidator();
        var model = new CurrencyModel { Currency = currency };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // =================================================================
    // MustBeValidCurrency — invalid currency values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustBeValidCurrency{T}"/> fails validation
    /// with a single failure for the property when the value object rejects the currency.
    /// </summary>
    [Theory]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("U$")]
    public void MustBeValidCurrency_WithInvalidCurrency_ShouldFailValidation(string currency)
    {
        // Arrange
        var validator = new CurrencyValueValidator();
        var model = new CurrencyModel { Currency = currency };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(CurrencyModel.Currency));
    }

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustBeValidCurrency{T}"/> reports the
    /// generic <c>BadRequestException</c> message and does not echo the attempted value back.
    /// </summary>
    [Theory]
    [InlineData("US")]
    [InlineData("USDD")]
    public void MustBeValidCurrency_WithInvalidCurrency_ShouldReportGenericBadRequestMessage(string currency)
    {
        // Arrange
        var validator = new CurrencyValueValidator();
        var model = new CurrencyModel { Currency = currency };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        ValidationFailure failure = result.Errors.Should().ContainSingle().Which;
        failure.ErrorMessage.Should().Be(BaseResponseMessages.BadRequest);
        failure.AttemptedValue.Should().BeNull();
    }

    // =================================================================
    // MustBeValidCurrency — missing values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="CurrencyValidatorExtensions.MustBeValidCurrency{T}"/> fails validation
    /// for null, empty and whitespace-only values, so the rule doubles as a required check.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MustBeValidCurrency_WithMissingCurrency_ShouldFailValidation(string? currency)
    {
        // Arrange
        var validator = new CurrencyValueValidator();
        var model = new CurrencyModel { Currency = currency! };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(CurrencyModel.Currency));
    }
}
