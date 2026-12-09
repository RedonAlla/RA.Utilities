using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using FluentAssertions;
using RA.Utilities.Api.Generators;

namespace RA.Utilities.Api.Tests.Generators;

/// <summary>
/// Contains unit tests for the <see cref="EquatableArray{T}"/> struct.
/// </summary>
public class EquatableArrayTests
{
    [Fact]
    public void Empty_ShouldHaveNoElements()
    {
        // Act
        EquatableArray<int> empty = EquatableArray<int>.Empty;

        // Assert
        empty.IsDefaultOrEmpty.Should().BeTrue();
        empty.Count.Should().Be(0);
    }

    [Fact]
    public void CountAndIndexer_ShouldExposeUnderlyingArray()
    {
        // Arrange
        EquatableArray<int> array = ImmutableArray.Create(1, 2, 3);

        // Assert
        array.Count.Should().Be(3);
        array[1].Should().Be(2);
    }

    [Fact]
    public void Enumeration_ShouldExposeUnderlyingArray()
    {
        // Arrange
        EquatableArray<int> array = ImmutableArray.Create(1, 2, 3);
        List<int> viaForeach = [];

        // Act
        foreach (int item in array)
            viaForeach.Add(item);

        // Assert
        viaForeach.Should().Equal(1, 2, 3);
        IEnumerable<int> sequence = array;
        using IEnumerator<int> enumerator = sequence.GetEnumerator();
        enumerator.MoveNext().Should().BeTrue();
        enumerator.Current.Should().Be(1);
        IEnumerator nonGeneric = ((IEnumerable)array).GetEnumerator();
        nonGeneric.MoveNext().Should().BeTrue();
        nonGeneric.Current.Should().Be(1);
    }

    [Fact]
    public void Equals_ShouldCompareByValue()
    {
        // Arrange
        EquatableArray<int> first = ImmutableArray.Create(1, 2, 3);
        EquatableArray<int> equal = ImmutableArray.Create(1, 2, 3);
        EquatableArray<int> different = ImmutableArray.Create(1, 2, 4);

        // Assert
        first.Equals(equal).Should().BeTrue();
        first.Equals(different).Should().BeFalse();
        first.GetHashCode().Should().Be(equal.GetHashCode());
    }

    [Fact]
    public void EqualsObject_ShouldHandleUnrelatedValues()
    {
        // Arrange
        EquatableArray<int> array = ImmutableArray.Create(1);
        EquatableArray<int> equal = ImmutableArray.Create(1);

        // Assert
        array.Equals((object)equal).Should().BeTrue();
        array.Equals("not an array").Should().BeFalse();
        array.Equals((object?)null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_ShouldBeStableForEmptyArrays()
    {
        // Act
        int hash = EquatableArray<int>.Empty.GetHashCode();

        // Assert
        hash.Should().Be(0);
    }

    [Fact]
    public void ImplicitConversions_ShouldRoundTrip()
    {
        // Arrange
        var immutable = ImmutableArray.Create(1, 2);
        EquatableArray<int> equatable = immutable;

        // Act
        ImmutableArray<int> roundTripped = equatable;

        // Assert
        roundTripped.Should().Equal(1, 2);
    }
}
