using System.Collections.Generic;

namespace RA.Utilities.Yarp.UI.Services;

/// <summary>
/// Classifies an operation error.
/// </summary>
public enum ErrorKind
{
    /// <summary>
    /// The requested resource does not exist.
    /// </summary>
    NotFound,

    /// <summary>
    /// The operation conflicts with the current state of the resource.
    /// </summary>
    Conflict,

    /// <summary>
    /// The request failed validation.
    /// </summary>
    Validation,

    /// <summary>
    /// The request is invalid for another reason.
    /// </summary>
    Invalid,
}

/// <summary>
/// Describes why an operation failed.
/// </summary>
/// <param name="Kind">The error category.</param>
/// <param name="Message">A human-readable error message, when available.</param>
/// <param name="Errors">Field-level validation errors, when <paramref name="Kind"/> is <see cref="ErrorKind.Validation"/>.</param>
public sealed record Error(
    ErrorKind Kind,
    string? Message = null,
    IDictionary<string, string[]>? Errors = null)
{
    /// <summary>
    /// Creates a not-found error.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    /// <returns>An error with <see cref="ErrorKind.NotFound"/>.</returns>
    public static Error NotFound(string message) => new(ErrorKind.NotFound, message);

    /// <summary>
    /// Creates a conflict error.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    /// <returns>An error with <see cref="ErrorKind.Conflict"/>.</returns>
    public static Error Conflict(string message) => new(ErrorKind.Conflict, message);

    /// <summary>
    /// Creates a validation error.
    /// </summary>
    /// <param name="errors">Field-level validation errors.</param>
    /// <returns>An error with <see cref="ErrorKind.Validation"/>.</returns>
    public static Error Validation(IDictionary<string, string[]> errors) =>
        new(ErrorKind.Validation, Errors: errors);

    /// <summary>
    /// Creates an invalid-request error.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    /// <returns>An error with <see cref="ErrorKind.Invalid"/>.</returns>
    public static Error Invalid(string message) => new(ErrorKind.Invalid, message);
}

/// <summary>
/// Represents the outcome of an operation that produces no value.
/// </summary>
/// <param name="Error">The error, or <see langword="null"/> when the operation succeeded.</param>
public readonly record struct Result(Error? Error)
{
    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool Succeeded => Error is null;

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A result without an error.</returns>
    public static Result Success() => new((Error?)null);

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="error">The error that describes the failure.</param>
    /// <returns>A result carrying <paramref name="error"/>.</returns>
    public static Result Fail(Error error) => new(error);
}

/// <summary>
/// Represents the outcome of an operation that produces a value.
/// </summary>
/// <typeparam name="T">The type of the produced value.</typeparam>
/// <param name="Value">The value produced on success; the default value when the operation failed.</param>
/// <param name="Error">The error, or <see langword="null"/> when the operation succeeded.</param>
public readonly record struct Result<T>(T Value, Error? Error)
{
    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool Succeeded => Error is null;

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="value">The value produced by the operation.</param>
    /// <returns>A result carrying <paramref name="value"/> and no error.</returns>
    public static Result<T> Success(T value) => new(value, null);

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="error">The error that describes the failure.</param>
    /// <returns>A result carrying <paramref name="error"/>.</returns>
    public static Result<T> Fail(Error error) => new(default!, error);
}
