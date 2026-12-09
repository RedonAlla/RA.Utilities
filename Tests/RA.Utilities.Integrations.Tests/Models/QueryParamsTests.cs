using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Integrations.Models;

namespace RA.Utilities.Integrations.Tests.Models;

/// <summary>
/// Contains unit tests for the <see cref="QueryParams"/> collection.
/// </summary>
public class QueryParamsTests
{
    /// <summary>
    /// Verifies that <see cref="QueryParams.Add(string, string)"/> appends a key/value pair.
    /// </summary>
    [Fact]
    public void Add_ShouldAppendKeyValuePair()
    {
        // Arrange
        QueryParams parameters = [];

        // Act
        parameters.Add("page", "2");

        // Assert
        parameters.Should().ContainSingle().Which.Should().Be(KeyValuePair.Create("page", "2"));
    }

    /// <summary>
    /// Verifies that an empty collection renders as an empty string.
    /// </summary>
    [Fact]
    public void ToString_WhenEmpty_ShouldReturnEmptyString()
    {
        // Arrange
        QueryParams parameters = [];

        // Act
        string result = parameters.ToString();

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that the rendered string URL-encodes keys and values and joins them with '&amp;'.
    /// </summary>
    [Fact]
    public void ToString_ShouldUrlEncodeAndJoinPairs()
    {
        // Arrange
        QueryParams parameters = [];
        parameters.Add("key 1", "v&2");
        parameters.Add("plain", "x");

        // Act
        string result = parameters.ToString();

        // Assert
        result.Should().Be("key+1=v%262&plain=x");
    }
}
