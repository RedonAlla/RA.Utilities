---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services
```

# ErrorKind

Classifies an [`Error`](./Error.md) so callers can branch on the failure category without parsing messages.

## Members

| Member | Value | Meaning |
|---|---|---|
| `NotFound` | `0` | The requested resource — cluster, route, configuration block, or entry — does not exist. |
| `Conflict` | `1` | The operation conflicts with the current state, such as a duplicate identifier or an existing one-to-one block. |
| `Validation` | `2` | The request breaks field-level rules; see `Error.Errors`. |
| `Invalid` | `3` | The request is malformed for another reason, such as unreadable JSON. |

## HTTP Mapping

| `ErrorKind` | Recommended status | Typical response |
|---|---|---|
| `NotFound` | `404 Not Found` | Empty body or a problem detail. |
| `Conflict` | `409 Conflict` | `Error.Message`. |
| `Validation` | `400 Bad Request` | `ValidationProblem` built from `Error.Errors`. |
| `Invalid` | `400 Bad Request` | `Error.Message`. |

```csharp showLineNumbers
return error.Kind switch
{
    ErrorKind.NotFound => Results.NotFound(),
    ErrorKind.Conflict => Results.Conflict(error.Message),
    ErrorKind.Validation => Results.ValidationProblem(
        error.Errors!.ToDictionary(pair => pair.Key, pair => pair.Value)),
    _ => Results.BadRequest(error.Message),
};
```

## Notes

- The enum is not part of a shared wire contract; it exists so UI code can decide how to present a failure.
- `Invalid` is reserved for input that cannot be interpreted at all. Rule violations use `Validation`.

## Related

- [`Error`](./Error.md) — the record that carries the kind.
- [`Result`](./Result.md) — the wrapper returned by every service.
