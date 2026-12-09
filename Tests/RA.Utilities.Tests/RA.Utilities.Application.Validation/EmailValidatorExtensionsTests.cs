using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using RA.Utilities.Application.Validation.Extensions;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Application.Validation;

/// <summary>
/// Contains unit tests for the <see cref="EmailValidatorExtensions"/> class.
/// </summary>
public class EmailValidatorExtensionsTests
{
    // =================================================================
    // Test models and validators
    // =================================================================

    private sealed class EmailModel
    {
        public string Email { get; set; } = string.Empty;
    }

    private sealed class EmailValidator : AbstractValidator<EmailModel>
    {
        public EmailValidator()
        {
            RuleFor(x => x.Email).MustBeValidEmail();
        }
    }

    private sealed class ContactModel
    {
        public EmailModel Email { get; set; } = new();
    }

    private sealed class ContactValidator : AbstractValidator<ContactModel>
    {
        public ContactValidator()
        {
            RuleFor(x => x.Email).SetValidator(new EmailValidator());
        }
    }

    // =================================================================
    // MustBeValidEmail — valid addresses
    // =================================================================

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> passes validation for
    /// addresses the value object accepts, including inputs that only differ by casing or padding.
    /// </summary>
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("USER@EXAMPLE.COM")]
    [InlineData("  user@example.com  ")]
    [InlineData("first.last+tag@sub.example.co")]
    public void MustBeValidEmail_WithValidEmail_ShouldPassValidation(string email)
    {
        // Arrange
        var validator = new EmailValidator();
        var model = new EmailModel { Email = email };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> reports no failure
    /// through the asynchronous validation path for a valid address.
    /// </summary>
    [Fact]
    public async Task MustBeValidEmail_WithValidEmail_ShouldPassAsyncValidation()
    {
        // Arrange
        var validator = new EmailValidator();
        var model = new EmailModel { Email = "user@example.com" };

        // Act
        ValidationResult result = await validator.ValidateAsync(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    // =================================================================
    // MustBeValidEmail — invalid addresses
    // =================================================================

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> fails validation with a
    /// single failure for the property when the value object rejects the address.
    /// </summary>
    [Theory]
    [InlineData("plainaddress")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user@@example.com")]
    [InlineData("user@example")]
    [InlineData("user example@test.com")]
    public void MustBeValidEmail_WithInvalidEmail_ShouldFailValidation(string email)
    {
        // Arrange
        var validator = new EmailValidator();
        var model = new EmailModel { Email = email };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(EmailModel.Email));
    }

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> reports the generic
    /// <c>BadRequestException</c> message and does not echo the attempted value back to the caller.
    /// </summary>
    [Theory]
    [InlineData("plainaddress")]
    [InlineData("user@@example.com")]
    public void MustBeValidEmail_WithInvalidEmail_ShouldReportGenericBadRequestMessage(string email)
    {
        // Arrange
        var validator = new EmailValidator();
        var model = new EmailModel { Email = email };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        ValidationFailure failure = result.Errors.Should().ContainSingle().Which;
        failure.ErrorMessage.Should().Be(BaseResponseMessages.BadRequest);
        failure.AttemptedValue.Should().BeNull();
    }

    // =================================================================
    // MustBeValidEmail — missing values
    // =================================================================

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> fails validation for
    /// null, empty and whitespace-only values, so the rule doubles as a required check instead of
    /// leaving requiredness to <c>NotNull()</c> or <c>NotEmpty()</c>.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void MustBeValidEmail_WithMissingEmail_ShouldFailValidation(string? email)
    {
        // Arrange
        var validator = new EmailValidator();
        var model = new EmailModel { Email = email! };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be(nameof(EmailModel.Email));
    }

    // =================================================================
    // MustBeValidEmail — failure property path
    // =================================================================

    /// <summary>
    /// Tests that <see cref="EmailValidatorExtensions.MustBeValidEmail{T}"/> attributes the failure
    /// to the full property path of a nested rule, not just the declaring property name.
    /// </summary>
    [Fact]
    public void MustBeValidEmail_WithInvalidNestedEmail_ShouldReportFullPropertyPath()
    {
        // Arrange
        var validator = new ContactValidator();
        var model = new ContactModel
        {
            Email = new EmailModel { Email = "not-an-email" }
        };

        // Act
        ValidationResult result = validator.Validate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .Which.PropertyName.Should().Be($"{nameof(ContactModel.Email)}.{nameof(EmailModel.Email)}");
    }
}
