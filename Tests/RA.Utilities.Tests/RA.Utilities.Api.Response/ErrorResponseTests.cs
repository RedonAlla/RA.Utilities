using FluentAssertions;
using RA.Utilities.Api.Response;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Api.Response;

/// <summary>
/// Contains unit tests for <see cref="ErrorResponse"/> and <see cref="ErrorResult"/>.
/// </summary>
public class ErrorResponseTests
{
    [Fact]
    public void ErrorResult_ShouldStoreOptionalDetails()
    {
        // Act
        var result = new ErrorResult { ErrorCode = "CODE", ErrorMessage = "message" };
        var minimal = new ErrorResult { ErrorMessage = "message" };

        // Assert
        result.ErrorCode.Should().Be("CODE");
        result.ErrorMessage.Should().Be("message");
        minimal.ErrorCode.Should().BeNull();
    }

    [Fact]
    public void ErrorResponse_Parameterless_ShouldUseDefaults()
    {
        // Act
        var response = new ErrorResponse();

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.InternalServerError);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Error);
        response.ResponseType.Should().Be(ResponseType.Error);
        response.Result.Should().BeNull();
    }

    [Fact]
    public void ErrorResponse_WithCodeAndMessage_ShouldStoreCustomValues()
    {
        // Act
        var response = new ErrorResponse(499, "custom message");

        // Assert
        response.ResponseCode.Should().Be(499);
        response.ResponseMessage.Should().Be("custom message");
        response.ResponseType.Should().Be(ResponseType.Error);
        response.Result.Should().BeNull();
    }

    [Fact]
    public void ErrorResponse_WithResult_ShouldStoreResultOrNull()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var withResult = new ErrorResponse(result);
        var withNull = new ErrorResponse((ErrorResult?)null);

        // Assert
        withResult.ResponseCode.Should().Be(BaseResponseCode.InternalServerError);
        withResult.ResponseMessage.Should().Be(BaseResponseMessages.Error);
        withResult.ResponseType.Should().Be(ResponseType.Error);
        withResult.Result.Should().BeSameAs(result);
        withNull.Result.Should().BeNull();
    }

    [Fact]
    public void ErrorResponse_WithResultAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new ErrorResponse(result, 499, "custom message");
        var fallback = new ErrorResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.Result.Should().BeSameAs(result);
        fallback.ResponseCode.Should().Be(BaseResponseCode.InternalServerError);
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.Error);
        fallback.Result.Should().BeSameAs(result);
    }
}

/// <summary>
/// Contains unit tests for <see cref="BadRequestResponse"/> and <see cref="BadRequestResult"/>.
/// </summary>
public class BadRequestResponseTests
{
    [Fact]
    public void BadRequestResult_ShouldStoreOptionalDetails()
    {
        // Act
        var result = new BadRequestResult
        {
            ErrorCode = "CODE",
            ErrorMessage = "message",
            PropertyName = "Email",
            AttemptedValue = "not-an-email",
            ExpectedValue = "user@example.com",
        };

        // Assert
        result.ErrorCode.Should().Be("CODE");
        result.ErrorMessage.Should().Be("message");
        result.PropertyName.Should().Be("Email");
        result.AttemptedValue.Should().Be("not-an-email");
        result.ExpectedValue.Should().Be("user@example.com");
    }

    [Fact]
    public void BadRequestResponse_WithSingleError_ShouldUseDefaults()
    {
        // Arrange
        var error = new BadRequestResult { ErrorMessage = "message" };

        // Act
        var response = new BadRequestResponse(error);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.BadRequest);
        response.ResponseMessage.Should().Be(BaseResponseMessages.BadRequest);
        response.ResponseType.Should().Be(ResponseType.BadRequest);
        response.Result.Should().ContainSingle().Which.Should().BeSameAs(error);
    }

    [Fact]
    public void BadRequestResponse_WithSingleErrorAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var error = new BadRequestResult { ErrorMessage = "message" };

        // Act
        var response = new BadRequestResponse(error, 499, "custom message");

        // Assert
        response.ResponseCode.Should().Be(499);
        response.ResponseMessage.Should().Be("custom message");
        response.ResponseType.Should().Be(ResponseType.BadRequest);
        response.Result.Should().ContainSingle().Which.Should().BeSameAs(error);
    }

    [Fact]
    public void BadRequestResponse_WithErrors_ShouldUseDefaults()
    {
        // Arrange
        var first = new BadRequestResult { ErrorMessage = "first" };
        var second = new BadRequestResult { ErrorMessage = "second" };

        // Act
        var response = new BadRequestResponse([first, second]);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.BadRequest);
        response.ResponseMessage.Should().Be(BaseResponseMessages.BadRequest);
        response.Result.Should().Equal(first, second);
    }

    [Fact]
    public void BadRequestResponse_WithErrorsAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var first = new BadRequestResult { ErrorMessage = "first" };
        var second = new BadRequestResult { ErrorMessage = "second" };

        // Act
        var response = new BadRequestResponse([first, second], 499, "custom message");

        // Assert
        response.ResponseCode.Should().Be(499);
        response.ResponseMessage.Should().Be("custom message");
        response.ResponseType.Should().Be(ResponseType.BadRequest);
        response.Result.Should().Equal(first, second);
    }
}

/// <summary>
/// Contains unit tests for <see cref="ConflictResponse"/> and <see cref="ConflictResult"/>.
/// </summary>
public class ConflictResponseTests
{
    [Fact]
    public void ConflictResult_ShouldStoreEntityValueAndFallbackMessage()
    {
        // Act
        var custom = new ConflictResult("User", 42, "CODE", "custom message");
        var fallback = new ConflictResult("User", 42, null, null!);

        // Assert
        custom.Entity.Should().Be("User");
        custom.Value.Should().Be(42);
        custom.ErrorCode.Should().Be("CODE");
        custom.ErrorMessage.Should().Be("custom message");
        fallback.ErrorCode.Should().BeNull();
        fallback.ErrorMessage.Should().Be(BaseResponseMessages.Conflict);
    }

    [Fact]
    public void ConflictResponse_WithModel_ShouldUseDefaults()
    {
        // Arrange
        var model = new ConflictResult("User", 42);

        // Act
        var response = new ConflictResponse(model);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Conflict);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Conflict);
        response.ResponseType.Should().Be(ResponseType.Conflict);
        response.Result.Should().BeSameAs(model);
    }

    [Fact]
    public void ConflictResponse_WithModelAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var model = new ConflictResult("User", 42);

        // Act
        var response = new ConflictResponse(model, 499, "custom message");

        // Assert
        response.ResponseCode.Should().Be(499);
        response.ResponseMessage.Should().Be("custom message");
        response.ResponseType.Should().Be(ResponseType.Conflict);
        response.Result.Should().BeSameAs(model);
    }
}

/// <summary>
/// Contains unit tests for <see cref="NotFoundResponse"/> and <see cref="NotFoundResult"/>.
/// </summary>
public class NotFoundResponseTests
{
    [Fact]
    public void NotFoundResult_ShouldStoreEntityValueAndMessages()
    {
        // Act
        var defaults = new NotFoundResult("User", 42);
        var fallback = new NotFoundResult("User", 42, message: null!);
        var custom = new NotFoundResult("User", 42, "CODE", "custom message");

        // Assert
        defaults.Entity.Should().Be("User");
        defaults.Value.Should().Be(42);
        defaults.ErrorCode.Should().Be(nameof(BaseResponseCode.NotFound));
        defaults.ErrorMessage.Should().BeEmpty();
        fallback.ErrorMessage.Should().Be(BaseResponseMessages.NotFound);
        custom.ErrorCode.Should().Be("CODE");
        custom.ErrorMessage.Should().Be("custom message");
    }

    [Fact]
    public void NotFoundResponse_WithModel_ShouldUseDefaults()
    {
        // Arrange
        var model = new NotFoundResult("User", 42);

        // Act
        var response = new NotFoundResponse(model);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.NotFound);
        response.ResponseMessage.Should().Be(BaseResponseMessages.NotFound);
        response.ResponseType.Should().Be(ResponseType.NotFound);
        response.Result.Should().BeSameAs(model);
    }

    [Fact]
    public void NotFoundResponse_WithModelAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var model = new NotFoundResult("User", 42);

        // Act
        var custom = new NotFoundResponse(model, 499, "custom message");
        var fallback = new NotFoundResponse(model, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.NotFound);
        custom.Result.Should().BeSameAs(model);
        fallback.ResponseCode.Should().Be(BaseResponseCode.NotFound);
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.NotFound);
    }
}

/// <summary>
/// Contains unit tests for <see cref="UnprocessableResponse"/>.
/// </summary>
public class UnprocessableResponseTests
{
    [Fact]
    public void UnprocessableResponse_Parameterless_ShouldUseDefaults()
    {
        // Act
        var response = new UnprocessableResponse();

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Unprocessable);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Unprocessable);
        response.ResponseType.Should().Be(ResponseType.Unprocessable);
        response.Result.Should().BeNull();
    }

    [Fact]
    public void UnprocessableResponse_WithCodeAndMessage_ShouldStoreThem()
    {
        // Act
        var custom = new UnprocessableResponse(499, "custom message");
        var fallback = new UnprocessableResponse(499, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.Unprocessable);
        custom.Result.Should().BeNull();
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.Unprocessable);
    }

    [Fact]
    public void UnprocessableResponse_WithResult_ShouldStoreResultOrFallbackResult()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var withResult = new UnprocessableResponse(result);
        var withNull = new UnprocessableResponse((ErrorResult)null!);

        // Assert
        withResult.ResponseCode.Should().Be(BaseResponseCode.Unprocessable);
        withResult.ResponseMessage.Should().Be(BaseResponseMessages.Unprocessable);
        withResult.Result.Should().BeSameAs(result);
        withNull.Result.Should().NotBeNull();
        withNull.Result.ErrorCode.Should().Be(nameof(BaseResponseCode.Unprocessable));
        withNull.Result.ErrorMessage.Should().Be(BaseResponseMessages.Unprocessable);
    }

    [Fact]
    public void UnprocessableResponse_WithResultAndCustomValues_ShouldStoreThem()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new UnprocessableResponse(result, 499, "custom message");
        var fallback = new UnprocessableResponse(null!, 499, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.Unprocessable);
        custom.Result.Should().BeSameAs(result);
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.Unprocessable);
        fallback.Result.Should().NotBeNull();
        fallback.Result.ErrorCode.Should().Be(nameof(BaseResponseCode.Unprocessable));
    }
}
