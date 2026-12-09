using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Assertions for the shape of the contract types.
/// </summary>
internal static class ContractAssertions
{
    /// <summary>
    /// Verifies that a property is annotated with the C# <c>required</c> modifier.
    /// </summary>
    /// <typeparam name="TContract">The contract type that declares the property.</typeparam>
    /// <param name="propertyName">The name of the property to inspect.</param>
    public static void AssertRequired<TContract>(string propertyName)
    {
        PropertyInfo? property = typeof(TContract).GetProperty(propertyName);

        property.Should().NotBeNull();
        property.GetCustomAttributes(typeof(RequiredMemberAttribute), inherit: true)
            .Should().NotBeEmpty($"{typeof(TContract).Name}.{propertyName} must be required");
    }

    /// <summary>
    /// Verifies that a contract does not expose a public property with the given name.
    /// </summary>
    /// <typeparam name="TContract">The contract type to inspect.</typeparam>
    /// <param name="propertyName">The property name that must not exist.</param>
    public static void AssertNoProperty<TContract>(string propertyName)
    {
        typeof(TContract).GetProperty(propertyName).Should().BeNull(
            $"{typeof(TContract).Name} must not expose a '{propertyName}' property");
    }
}
