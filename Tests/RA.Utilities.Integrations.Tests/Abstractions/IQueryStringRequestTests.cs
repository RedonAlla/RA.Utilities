using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Integrations.Abstractions;
using RA.Utilities.Integrations.Models;

namespace RA.Utilities.Integrations.Tests.Abstractions;

/// <summary>
/// Contains unit tests for the default members of <see cref="IQueryStringRequest"/>.
/// </summary>
public class IQueryStringRequestTests
{
    /// <summary>
    /// Verifies that the default <see cref="IQueryStringRequest.ToQueryString"/> implementation
    /// appends the encoded parameters to the action.
    /// </summary>
    [Fact]
    public void ToQueryString_DefaultImplementation_ShouldAppendEncodedParameters()
    {
        // Arrange
        IQueryStringRequest request = new TestQueryStringRequest();

        // Act
        string result = request.ToQueryString("orders");

        // Assert
        result.Should().Be("orders?page=2&search=a%20b");
    }

    /// <summary>
    /// Verifies that the default implementation returns the bare action when there are no parameters.
    /// </summary>
    [Fact]
    public void ToQueryString_WithoutParameters_ShouldReturnBareAction()
    {
        // Arrange
        IQueryStringRequest request = new EmptyQueryStringRequest();

        // Act
        string result = request.ToQueryString("orders");

        // Assert
        result.Should().Be("orders");
    }

    /// <summary>
    /// A request model with query parameters.
    /// </summary>
    private sealed class TestQueryStringRequest : IQueryStringRequest
    {
        /// <inheritdoc/>
        public QueryParams QueryStringValues() =>
        [
            KeyValuePair.Create("page", "2"),
            KeyValuePair.Create("search", "a b"),
        ];
    }

    /// <summary>
    /// A request model without query parameters.
    /// </summary>
    private sealed class EmptyQueryStringRequest : IQueryStringRequest
    {
        /// <inheritdoc/>
        public QueryParams QueryStringValues() => [];
    }
}
