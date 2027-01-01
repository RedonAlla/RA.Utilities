---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services
```

# Error

Describes why an operation failed. Services return errors through
[`Result` / `Result<T>`](./Result.md); callers normally only read them, not construct them.

## Properties

| Property | Type | Description |
|---|---|---|
| `Kind` | [`ErrorKind`](./ErrorKind.md) | The error category. |
| `Message` | `string?` | A human-readable message. Always set on `NotFound`, `Conflict`, and `Invalid` errors returned by the services. |
| `Errors` | `IDictionary<string, string[]>?` | Field-level validation messages, keyed by field or path. |

## Factory Methods

| Method | `Kind` | `Message` | `Errors` |
|---|---|---|---|
| `Error.NotFound(string message)` | `NotFound` | The supplied message | `null` |
| `Error.Conflict(string message)` | `Conflict` | The supplied message | `null` |
| `Error.Validation(IDictionary<string, string[]> errors)` | `Validation` | `null` | The supplied dictionary |
| `Error.Invalid(string message)` | `Invalid` | The supplied message | `null` |

```csharp showLineNumbers
using RA.Utilities.Yarp.UI.Services;

Error notFound = Error.NotFound("Route 'orders-api' was not found.");

Error conflict = Error.Conflict("Cluster 'orders-cluster' already exists.");

Error validation = Error.Validation(new Dictionary<string, string[]>
{
    ["Name"] = ["Name must be unique (case-sensitive)."],
});

Error invalid = Error.Invalid("The file is not a valid JSON configuration.");
```

## Field Keys Used by the Services

The CRUD services key `Errors` by contract property name, so a UI can attach messages to form fields:

| Scenario | Key | Message (example) |
|---|---|---|
| Duplicate destination name | `Name` (`nameof(DestinationBaseContract.Name)`) | `Name must be unique (case-sensitive).` |
| Destination body name mismatch | `Name` | `Name in the body must match 'catalog-1'.` |
| Route body ID mismatch | `RouteId` | `RouteId in the body must match 'orders-api'.` |
| Unknown cluster referenced by a route | `ClusterId` | `Cluster 'missing' does not exist.` |
| Duplicate transform position + key | `Key` | `Position and Key must be unique for a route.` |
| Empty import file | `file` | `A non-empty JSON configuration file is required.` |
| Missing or empty proxy section | `ReverseProxy` | `The file must contain a 'ReverseProxy' section.` |
| Import validation failure | `Clusters['id'].Property`, `Routes['id'].Property` | The validator message for that property. |

## Usage

```csharp showLineNumbers
Result<RouteContract> result = await routes.GetAsync(routeId, ct);

if (!result.Succeeded)
{
    Error error = result.Error!;

    if (error.Kind == ErrorKind.Validation && error.Errors is not null)
    {
        foreach ((string field, string[] messages) in error.Errors)
            Console.WriteLine($"{field}: {string.Join("; ", messages)}");
    }
    else
    {
        Console.WriteLine(error.Message ?? error.Kind.ToString());
    }
}
```

## Notes

- `Error` is a sealed record, so two errors with the same values compare equal.
- `Error.NotFound(message)` requires a message. The services include the missing resource, for example `Cluster 'orders-cluster' was not found.` or `Route 'orders-api' has no transforms.`
- For `Validation`, the message itself is `null`; use the `Errors` dictionary.

## Related

- [`Result`](./Result.md) — the wrapper that carries an error.
- [`ErrorKind`](./ErrorKind.md) — the categories and their HTTP mapping.
