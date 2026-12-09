using FluentAssertions;
using RA.Utilities.Api.Response;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Api.Response;

/// <summary>
/// Contains unit tests for <see cref="ForbiddenResponse"/>.
/// </summary>
public class ForbiddenResponseTests
{
    [Fact]
    public void ForbiddenResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new ForbiddenResponse(499, "custom message");
        var withNullResult = new ForbiddenResponse((ErrorResult?)null);
        var withResult = new ForbiddenResponse(result);
        var withResultAndCustomValues = new ForbiddenResponse(result, 499, "custom message");
        var withFallbackValues = new ForbiddenResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.Forbidden);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.Forbidden);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.Forbidden);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.Forbidden);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.Forbidden);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.Forbidden);
    }
}

/// <summary>
/// Contains unit tests for <see cref="UnauthorizedResponse"/>.
/// </summary>
public class UnauthorizedResponseTests
{
    [Fact]
    public void UnauthorizedResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new UnauthorizedResponse(499, "custom message");
        var withNullResult = new UnauthorizedResponse((ErrorResult?)null);
        var withResult = new UnauthorizedResponse(result);
        var withResultAndCustomValues = new UnauthorizedResponse(result, 499, "custom message");
        var withFallbackValues = new UnauthorizedResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.Unauthorized);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.Unauthorized);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.Unauthorized);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.Unauthorized);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.Unauthorized);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.Unauthorized);
    }
}

/// <summary>
/// Contains unit tests for <see cref="PaymentRequiredResponse"/>.
/// </summary>
public class PaymentRequiredResponseTests
{
    [Fact]
    public void PaymentRequiredResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new PaymentRequiredResponse(499, "custom message");
        var withNullResult = new PaymentRequiredResponse((ErrorResult?)null);
        var withResult = new PaymentRequiredResponse(result);
        var withResultAndCustomValues = new PaymentRequiredResponse(result, 499, "custom message");
        var withFallbackValues = new PaymentRequiredResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.PaymentRequired);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.PaymentRequired);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.PaymentRequired);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.PaymentRequired);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.PaymentRequired);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.PaymentRequired);
    }
}

/// <summary>
/// Contains unit tests for <see cref="ServiceUnavailableResponse"/>.
/// </summary>
public class ServiceUnavailableResponseTests
{
    [Fact]
    public void ServiceUnavailableResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new ServiceUnavailableResponse(499, "custom message");
        var withNullResult = new ServiceUnavailableResponse((ErrorResult?)null);
        var withResult = new ServiceUnavailableResponse(result);
        var withResultAndCustomValues = new ServiceUnavailableResponse(result, 499, "custom message");
        var withFallbackValues = new ServiceUnavailableResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.ServiceUnavailable);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.ServiceUnavailable);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.ServiceUnavailable);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.ServiceUnavailable);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.ServiceUnavailable);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.ServiceUnavailable);
    }
}

/// <summary>
/// Contains unit tests for <see cref="GatewayTimeoutResponse"/>.
/// </summary>
public class GatewayTimeoutResponseTests
{
    [Fact]
    public void GatewayTimeoutResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new GatewayTimeoutResponse(499, "custom message");
        var withNullResult = new GatewayTimeoutResponse((ErrorResult?)null);
        var withResult = new GatewayTimeoutResponse(result);
        var withResultAndCustomValues = new GatewayTimeoutResponse(result, 499, "custom message");
        var withFallbackValues = new GatewayTimeoutResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.GatewayTimeout);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.GatewayTimeout);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.GatewayTimeout);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.GatewayTimeout);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.GatewayTimeout);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.GatewayTimeout);
    }
}

/// <summary>
/// Contains unit tests for <see cref="TooManyRequestsResponse"/>.
/// </summary>
public class TooManyRequestsResponseTests
{
    [Fact]
    public void TooManyRequestsResponse_ShouldCoverEveryConstructor()
    {
        // Arrange
        var result = new ErrorResult { ErrorMessage = "message" };

        // Act
        var custom = new TooManyRequestsResponse(499, "custom message");
        var withNullResult = new TooManyRequestsResponse((ErrorResult?)null);
        var withResult = new TooManyRequestsResponse(result);
        var withResultAndCustomValues = new TooManyRequestsResponse(result, 499, "custom message");
        var withFallbackValues = new TooManyRequestsResponse(result, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(499);
        custom.ResponseMessage.Should().Be("custom message");
        custom.ResponseType.Should().Be(ResponseType.TooManyRequests);
        custom.Result.Should().BeNull();
        withNullResult.ResponseCode.Should().Be(BaseResponseCode.TooManyRequests);
        withNullResult.ResponseMessage.Should().Be(BaseResponseMessages.TooManyRequests);
        withNullResult.Result.Should().BeNull();
        withResult.Result.Should().BeSameAs(result);
        withResultAndCustomValues.ResponseCode.Should().Be(499);
        withResultAndCustomValues.ResponseMessage.Should().Be("custom message");
        withResultAndCustomValues.ResponseType.Should().Be(ResponseType.TooManyRequests);
        withResultAndCustomValues.Result.Should().BeSameAs(result);
        withFallbackValues.ResponseCode.Should().Be(BaseResponseCode.TooManyRequests);
        withFallbackValues.ResponseMessage.Should().Be(BaseResponseMessages.TooManyRequests);
    }
}
