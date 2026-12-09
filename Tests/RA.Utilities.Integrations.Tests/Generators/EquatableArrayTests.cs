using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using FluentAssertions;
using RA.Utilities.Integrations.Generators;

namespace RA.Utilities.Integrations.Tests.Generators;

/// <summary>
/// Contains unit tests for the <see cref="EquatableArray{T}"/> value type.
/// </summary>
public class EquatableArrayTests
{
    /// <summary>
    /// Verifies that the static <see cref="EquatableArray{T}.Empty"/> instance is empty.
    /// </summary>
    [Fact]
    public void Empty_ShouldBeDefaultOrEmpty()
    {
        // Act
        EquatableArray<string> empty = EquatableArray<string>.Empty;

        // Assert
        empty.IsDefaultOrEmpty.Should().BeTrue();
        empty.Count.Should().Be(0);
        empty.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that a default instance is reported as default or empty.
    /// </summary>
    [Fact]
    public void Default_ShouldBeDefaultOrEmpty()
    {
        // Act
        EquatableArray<string> defaultArray = default;

        // Assert
        defaultArray.IsDefaultOrEmpty.Should().BeTrue();
        defaultArray.Count.Should().Be(0);
    }

    /// <summary>
    /// Verifies the implicit conversion from an immutable array, the count, the indexer and all enumerators.
    /// </summary>
    [Fact]
    public void WrappedArray_ShouldExposeCountIndexerAndEnumerators()
    {
        // Arrange
        EquatableArray<int> array = ImmutableArray.Create(1, 2, 3);

        // Act / Assert
        array.IsDefaultOrEmpty.Should().BeFalse();
        array.Count.Should().Be(3);
        array[1].Should().Be(2);
        array.Should().Equal(1, 2, 3);
        ((IEnumerable<int>)array).Should().Equal(1, 2, 3);
        ((IEnumerable)array).Cast<int>().Should().Equal(1, 2, 3);

        List<int> nonGenericValues = [];
        foreach (object value in (IEnumerable)array)
        {
            nonGenericValues.Add((int)value);
        }

        nonGenericValues.Should().Equal(1, 2, 3);

        IEnumerator enumerator = ((IEnumerable)array).GetEnumerator();
        enumerator.MoveNext().Should().BeTrue();
        enumerator.Current.Should().Be(1);
    }

    /// <summary>
    /// Verifies that equality is value-based and that the hash code is stable for equal contents.
    /// </summary>
    [Fact]
    public void Equals_ShouldBeValueBased()
    {
        // Arrange
        EquatableArray<int> array = ImmutableArray.Create(1, 2, 3);
        EquatableArray<int> same = ImmutableArray.Create(1, 2, 3);
        EquatableArray<int> different = ImmutableArray.Create(1, 2, 4);
        EquatableArray<int> shorter = ImmutableArray.Create(1, 2);

        // Act / Assert
        array.Equals(same).Should().BeTrue();
        array.Equals(different).Should().BeFalse();
        array.Equals(shorter).Should().BeFalse();

        array.Equals((object)same).Should().BeTrue();
        array.Equals((object)different).Should().BeFalse();
        array.Equals("not an array").Should().BeFalse();
        array.Equals(null).Should().BeFalse();

        array.GetHashCode().Should().Be(same.GetHashCode());
        array.GetHashCode().Should().NotBe(different.GetHashCode());
        EquatableArray<int>.Empty.GetHashCode().Should().Be(0);
    }

    /// <summary>
    /// Verifies the implicit conversion back into an immutable array.
    /// </summary>
    [Fact]
    public void ImplicitConversion_ToImmutableArray_ShouldPreserveContents()
    {
        // Arrange
        EquatableArray<string> array = ImmutableArray.Create("a", "b");

        // Act
        ImmutableArray<string> immutable = array;

        // Assert
        immutable.Should().Equal("a", "b");
    }
}
