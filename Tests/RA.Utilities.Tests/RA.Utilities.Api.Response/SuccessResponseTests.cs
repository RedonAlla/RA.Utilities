using FluentAssertions;
using RA.Utilities.Api.Response;
using RA.Utilities.Core.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Api.Response;

/// <summary>
/// Contains unit tests for the base <see cref="Response{T}"/> and <see cref="SuccessResponse{T}"/> types.
/// </summary>
public class SuccessResponseTests
{
    [Fact]
    public void Response_ObjectInitializer_ShouldStoreEveryProperty()
    {
        // Act
        var response = new Response<string>
        {
            ResponseCode = 200,
            ResponseType = ResponseType.Success,
            ResponseMessage = "ok",
            Result = "data",
        };

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Success);
        response.ResponseType.Should().Be(ResponseType.Success);
        response.ResponseMessage.Should().Be("ok");
        response.Result.Should().Be("data");
    }

    [Fact]
    public void SuccessResponse_WithResult_ShouldUseDefaults()
    {
        // Act
        var response = new SuccessResponse<long>(42L);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Success);
        response.ResponseType.Should().Be(ResponseType.Success);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Success);
        response.Result.Should().Be(42L);
    }

    [Fact]
    public void SuccessResponse_Parameterless_ShouldUseDefaultsAndDefaultResult()
    {
        // Act
        var response = new SuccessResponse<long>();

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Success);
        response.ResponseType.Should().Be(ResponseType.Success);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Success);
        response.Result.Should().Be(0L);
    }

    [Fact]
    public void SuccessResponse_WithResponseCode_ShouldStoreCustomCode()
    {
        // Act
        var response = new SuccessResponse<long>(201);

        // Assert
        response.ResponseCode.Should().Be(201);
        response.ResponseType.Should().Be(ResponseType.Success);
        response.ResponseMessage.Should().Be(BaseResponseMessages.Success);
        response.Result.Should().Be(0L);
    }

    [Fact]
    public void SuccessResponse_WithResponseMessage_ShouldStoreCustomMessage()
    {
        // Act
        var response = new SuccessResponse<long>("created");
        var fallback = new SuccessResponse<long>((string)null!);

        // Assert
        response.ResponseCode.Should().Be(BaseResponseCode.Success);
        response.ResponseMessage.Should().Be("created");
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.Success);
    }

    [Fact]
    public void SuccessResponse_WithResultAndCustomValues_ShouldStoreThem()
    {
        // Act
        var custom = new SuccessResponse<long>(42L, 202, "accepted");
        var fallback = new SuccessResponse<long>(42L, null, null!);

        // Assert
        custom.ResponseCode.Should().Be(202);
        custom.ResponseMessage.Should().Be("accepted");
        custom.ResponseType.Should().Be(ResponseType.Success);
        custom.Result.Should().Be(42L);
        fallback.ResponseCode.Should().Be(BaseResponseCode.Success);
        fallback.ResponseMessage.Should().Be(BaseResponseMessages.Success);
        fallback.Result.Should().Be(42L);
    }
}
