using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using FluentAssertions;
using RA.Utilities.Dispatcher.Generators;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Contains coverage tests for <see cref="EquatableArray{T}"/>.
/// </summary>
public class EquatableArrayTests
{
    [Fact]
    public void Empty_IsDefaultOrEmpty()
    {
        // Assert
        EquatableArray<int>.Empty.IsDefaultOrEmpty.Should().BeTrue();
        EquatableArray<int>.Empty.Count.Should().Be(0);
        default(EquatableArray<int>).IsDefaultOrEmpty.Should().BeTrue();
    }

    [Fact]
    public void Constructor_ExposesElements()
    {
        // Arrange
        var array = new EquatableArray<int>(ImmutableArray.Create(1, 2, 3));

        // Assert
        array.IsDefaultOrEmpty.Should().BeFalse();
        array.Count.Should().Be(3);
        array[0].Should().Be(1);
        array[2].Should().Be(3);
    }

    [Fact]
    public void Enumeration_ReturnsElements()
    {
        // Arrange
        var array = new EquatableArray<int>(ImmutableArray.Create(1, 2, 3));

        // Act
        var structEnumeration = new List<int>();
        foreach (int item in array)
        {
            structEnumeration.Add(item);
        }

        var genericEnumeration = new List<int>();
        foreach (int item in (IEnumerable<int>)array)
        {
            genericEnumeration.Add(item);
        }

        IEnumerator nonGenericEnumerator = ((IEnumerable)array).GetEnumerator();
        int nonGenericCount = 0;
        while (nonGenericEnumerator.MoveNext())
        {
            nonGenericCount++;
        }

        // Assert
        structEnumeration.Should().Equal(1, 2, 3);
        genericEnumeration.Should().Equal(1, 2, 3);
        nonGenericCount.Should().Be(3);
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        // Arrange
        var first = new EquatableArray<int>(ImmutableArray.Create(1, 2, 3));
        var sameValues = new EquatableArray<int>(ImmutableArray.Create(1, 2, 3));
        var differentValues = new EquatableArray<int>(ImmutableArray.Create(1, 2, 4));
        var differentOrder = new EquatableArray<int>(ImmutableArray.Create(3, 2, 1));

        // Assert
        first.Equals(sameValues).Should().BeTrue();
        first.Equals(differentValues).Should().BeFalse();
        first.Equals(differentOrder).Should().BeFalse();
        first.GetHashCode().Should().Be(sameValues.GetHashCode());
        first.GetHashCode().Should().NotBe(differentValues.GetHashCode());
    }

    [Fact]
    public void EqualsObject_HandlesOtherTypes()
    {
        // Arrange
        var array = new EquatableArray<int>(ImmutableArray.Create(1));
        object sameValue = new EquatableArray<int>(ImmutableArray.Create(1));

        // Assert
        array.Equals(sameValue).Should().BeTrue();
        array.Equals(null).Should().BeFalse();
        array.Equals("not-an-array").Should().BeFalse();
    }

    [Fact]
    public void ImplicitConversions_RoundTrip()
    {
        // Arrange
        var values = ImmutableArray.Create(1, 2);

        // Act
        var equatable = (EquatableArray<int>)values;
        var back = (ImmutableArray<int>)equatable;

        // Assert
        equatable.Count.Should().Be(2);
        back.Should().Equal(values);
    }
}
