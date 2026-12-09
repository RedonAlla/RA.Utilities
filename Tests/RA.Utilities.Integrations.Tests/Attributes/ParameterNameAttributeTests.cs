using System;
using FluentAssertions;
using RA.Utilities.Integrations.Attributes;

namespace RA.Utilities.Integrations.Tests.Attributes;

/// <summary>
/// Contains unit tests for the parameter container marker attributes and the
/// parameter-name override attributes.
/// </summary>
public class ParameterNameAttributeTests
{
    /// <summary>
    /// Verifies that the header name attribute stores the provided name.
    /// </summary>
    [Fact]
    public void HeaderParameterNameAttribute_StoresName()
    {
        // Act
        string name = new HeaderParameterNameAttribute("x-api-key").Name;

        // Assert
        name.Should().Be("x-api-key");
    }

    /// <summary>
    /// Verifies that the header name attribute rejects a null name.
    /// </summary>
    [Fact]
    public void HeaderParameterNameAttribute_WithNull_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new HeaderParameterNameAttribute(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("name");
    }

    /// <summary>
    /// Verifies that the query name attribute stores the provided name.
    /// </summary>
    [Fact]
    public void QueryParameterNameAttribute_StoresName()
    {
        // Act
        string name = new QueryParameterNameAttribute("category_id").Name;

        // Assert
        name.Should().Be("category_id");
    }

    /// <summary>
    /// Verifies that the query name attribute rejects a null name.
    /// </summary>
    [Fact]
    public void QueryParameterNameAttribute_WithNull_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new QueryParameterNameAttribute(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("name");
    }

    /// <summary>
    /// Verifies that the parameter container marker attributes can be applied and constructed.
    /// </summary>
    [Fact]
    public void ContainerMarkerAttributes_CanBeConstructed()
    {
        // Assert
        new HeaderParametersAttribute().Should().NotBeNull();
        new QueryParametersAttribute().Should().NotBeNull();
    }
}
