using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using RA.Utilities.Application.Validation.Extensions;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Application.Validation;

/// <summary>
/// Contains unit tests for the <see cref="SsnValidatorExtensions"/> class.
/// </summary>
public class SsnValidatorExtensionsTests
{
    // =================================================================
    // Test models and validators
    // =================================================================

    private sealed class PersonModel
    {
        public string Ssn { get; set; } = string.Empty;
    }

    private sealed class PersonValidator : AbstractValidator<PersonModel>
    {
        public PersonValidator()
        {
            RuleFor(x => x.Ssn).MustBeValidSsn();
        }
    }

    private sealed class EmployeeModel
    {
        public PersonModel Person { get; set; } = new();
    }

    private sealed class EmployeeValidator : AbstractValidator<EmployeeModel>
    {
        public EmployeeValidator()
        {
            RuleFor(x => x.Person).SetValidator(new PersonValidator());
        }
    }

    // =================================================================
    // MustBeValidSsn — valid values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> passes validation for SSNs
    /// the value object accepts, including inputs that only differ by casing or padding.
    /// </summary>
    [Theory]
    [InlineData("J01234567R")]
    [InlineData("j01234567r")]
    [InlineData("  J01234567R  ")]
    public void MustBeValidSsn_WithValidSsn_ShouldPassValidation(string ssn)
    {
        // Arrange
        var validator = new PersonValidator();
        var model = new PersonModel { Ssn = ssn };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> reports no failure through
    /// the asynchronous validation path for a valid SSN.
    /// </summary>
    [Fact]
    public async Task MustBeValidSsn_WithValidSsn_ShouldPassAsyncValidation()
    {
        // Arrange
        var validator = new PersonValidator();
        var model = new PersonModel { Ssn = "J01234567R" };

        // Act
        ValidationResult result = await validator.ValidateAsync(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // =================================================================
    // MustBeValidSsn — invalid values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> fails validation with a
    /// single failure for the property when the value object rejects the SSN, whether the input is
    /// structurally invalid or has the wrong length.
    /// </summary>
    [Theory]
    [InlineData("J0123456R")] // too few digits
    [InlineData("J012345678R")] // too many digits
    [InlineData("J0123456789R")] // longer than the allowed maximum
    [InlineData("01234567R")] // first character must be a letter
    [InlineData("J01234567")] // missing the trailing letter
    [InlineData("JJ1234567R")] // second character must be a digit
    [InlineData("J0123456-R")] // punctuation is not allowed
    public void MustBeValidSsn_WithInvalidSsn_ShouldFailValidation(string ssn)
    {
        // Arrange
        var validator = new PersonValidator();
        var model = new PersonModel { Ssn = ssn };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(PersonModel.Ssn));
    }

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> reports the generic
    /// <c>BadRequestException</c> message and does not echo the attempted value back to the caller.
    /// </summary>
    [Theory]
    [InlineData("J0123456R")] // structural failure
    [InlineData("J0123456789R")] // length failure
    public void MustBeValidSsn_WithInvalidSsn_ShouldReportGenericBadRequestMessage(string ssn)
    {
        // Arrange
        var validator = new PersonValidator();
        var model = new PersonModel { Ssn = ssn };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        ValidationFailure failure = result.Errors.Should().ContainSingle().Which;
        failure.ErrorMessage.Should().Be(BaseResponseMessages.BadRequest);
        failure.AttemptedValue.Should().BeNull();
    }

    // =================================================================
    // MustBeValidSsn — missing values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> fails validation for null,
    /// empty and whitespace-only values, so the rule doubles as a required check instead of leaving
    /// requiredness to <c>NotNull()</c> or <c>NotEmpty()</c>.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void MustBeValidSsn_WithMissingSsn_ShouldFailValidation(string? ssn)
    {
        // Arrange
        var validator = new PersonValidator();
        var model = new PersonModel { Ssn = ssn! };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(PersonModel.Ssn));
    }

    // =================================================================
    // MustBeValidSsn — failure property path
    // =================================================================

    /// <summary>
    /// Tests that <see cref="SsnValidatorExtensions.MustBeValidSsn{T}"/> attributes the failure to
    /// the full property path of a nested rule, not just the declaring property name.
    /// </summary>
    [Fact]
    public void MustBeValidSsn_WithInvalidNestedSsn_ShouldReportFullPropertyPath()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var model = new EmployeeModel
        {
            Person = new PersonModel { Ssn = "not-an-ssn" }
        };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be($"{nameof(EmployeeModel.Person)}.{nameof(PersonModel.Ssn)}");
    }
}
