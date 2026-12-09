using FluentAssertions;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Core.Constants;

/// <summary>
/// Contains unit tests for the shared constant containers, pinning the public contract values.
/// </summary>
public class ConstantsTests
{
    [Fact]
    public void BaseErrorCode_ExposesTheDocumentedErrorCodes()
    {
        // Assert
        BaseErrorCode.EmailRequired.Should().Be("REQUIRED_EMAIL");
        BaseErrorCode.EmailMaxLength.Should().Be("EMAIL_MAX_LENGTH");
        BaseErrorCode.EmailNotValid.Should().Be("INVALID_EMAIL");
        BaseErrorCode.CurrencyRequired.Should().Be("REQUIRED_CURRENCY");
        BaseErrorCode.CurrencyLength.Should().Be("CURRENCY_LENGTH");
        BaseErrorCode.CurrencyMismatch.Should().Be("CURRENCY_MISMATCH");
        BaseErrorCode.PositiveMoney.Should().Be("POSITIVE_MONEY");
        BaseErrorCode.SsnRequired.Should().Be("REQUIRED_SSN");
        BaseErrorCode.SsnLength.Should().Be("SSN_LENGTH");
        BaseErrorCode.SsnNotValid.Should().Be("NOT_VALID_SSN");
        BaseErrorCode.IbanRequired.Should().Be("REQUIRED_IBAN");
        BaseErrorCode.IbanLength.Should().Be("IBAN_LENGTH");
        BaseErrorCode.IbanNotValid.Should().Be("NOT_VALID_IBAN");
        BaseErrorCode.IbanCheckDigits.Should().Be("IBAN_CHECK_DIGITS");
    }

    [Fact]
    public void BaseErrorMessage_ExposesTheDocumentedErrorMessages()
    {
        // Assert
        BaseErrorMessage.EmailRequired.Should().Be("The 'Email address' field is required.");
        BaseErrorMessage.EmailNotValid.Should().Be("'Email address' format is invalid.");
        BaseErrorMessage.CurrencyRequired.Should().Be("The 'Currency' field is required.");
        BaseErrorMessage.CurrencyLength.Should().Be("'Currency' must be exact 3 characters.");
        BaseErrorMessage.CurrencyMismatch.Should().Be("Currency mismatch");
        BaseErrorMessage.PositiveMoney.Should().Be("POSITIVE_MONEY");
        BaseErrorMessage.SsnRequired.Should().Be("The 'SSN' field is required.");
        BaseErrorMessage.SsnLength.Should().Be("'SSN' must be exact 10 characters.");
        BaseErrorMessage.SsnNotValid.Should().Be("'SSN' format is invalid.");
        BaseErrorMessage.IbanRequired.Should().Be("The 'IBAN' field is required.");
        BaseErrorMessage.IbanLength.Should().Be("'IBAN' length does not match the expected length for its country.");
        BaseErrorMessage.IbanNotValid.Should().Be("'IBAN' format is invalid.");
        BaseErrorMessage.IbanCheckDigits.Should().Be("'IBAN' check digits are invalid.");
    }

    [Fact]
    public void BaseResponseCode_ExposesTheDocumentedHttpStatusCodes()
    {
        // Assert
        BaseResponseCode.Success.Should().Be(200);
        BaseResponseCode.Created.Should().Be(201);
        BaseResponseCode.Accepted.Should().Be(202);
        BaseResponseCode.NoContent.Should().Be(204);
        BaseResponseCode.BadRequest.Should().Be(400);
        BaseResponseCode.Unauthorized.Should().Be(401);
        BaseResponseCode.PaymentRequired.Should().Be(402);
        BaseResponseCode.Forbidden.Should().Be(403);
        BaseResponseCode.NotFound.Should().Be(404);
        BaseResponseCode.Conflict.Should().Be(409);
        BaseResponseCode.Unprocessable.Should().Be(422);
        BaseResponseCode.TooManyRequests.Should().Be(429);
        BaseResponseCode.InternalServerError.Should().Be(500);
        BaseResponseCode.ServiceUnavailable.Should().Be(503);
        BaseResponseCode.GatewayTimeout.Should().Be(504);
    }

    [Fact]
    public void BaseResponseMessages_ExposesTheDocumentedResponseMessages()
    {
        // Assert
        BaseResponseMessages.Success.Should().Be("Operation completed successfully.");
        BaseResponseMessages.Created.Should().Be("Resource created successfully.");
        BaseResponseMessages.Updated.Should().Be("Resource updated successfully.");
        BaseResponseMessages.Deleted.Should().Be("Resource deleted successfully.");
        BaseResponseMessages.Accepted.Should().Be("The request has been accepted for processing.");
        BaseResponseMessages.NoContent.Should().Be("No content.");
        BaseResponseMessages.BadRequest.Should().Be("The request is invalid.");
        BaseResponseMessages.NotFound.Should().Be("The requested resource was not found.");
        BaseResponseMessages.Unauthorized.Should().Be("Authentication failed or is missing.");
        BaseResponseMessages.Forbidden.Should().Be("You do not have permission to access this resource.");
        BaseResponseMessages.PaymentRequired.Should().Be("Payment is required to access this resource.");
        BaseResponseMessages.Conflict.Should().Be("A conflict occurred with the current state of the resource.");
        BaseResponseMessages.InternalServerError.Should().Be("An unexpected error occurred on the server.");
        BaseResponseMessages.Error.Should().Be("Something happened on our end.");
        BaseResponseMessages.Unprocessable.Should().Be("Unprocessable entity.");
        BaseResponseMessages.GatewayTimeout.Should().Be(
            "The server, while acting as a gateway or proxy, did not receive a timely response from the upstream server.");
        BaseResponseMessages.TooManyRequests.Should().Be("Too many requests. Please try again later.");
        BaseResponseMessages.ServiceUnavailable.Should().Be(
            "The service is temporarily unavailable. Please try again later.");
    }

    [Fact]
    public void HeaderParameters_ExposesTheDocumentedHeaderNames()
    {
        // Assert
        HeaderParameters.XRequestId.Should().Be("x-request-id");
        HeaderParameters.TraceId.Should().Be("trace-id");
        HeaderParameters.Location.Should().Be("location");
        HeaderParameters.Authorization.Should().Be("Authorization");
    }
}
