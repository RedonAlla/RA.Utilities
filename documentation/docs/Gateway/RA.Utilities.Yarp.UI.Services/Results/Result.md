---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services
```

# Result

Two structs represent the outcome of an operation:

- `Result` — the operation produces no value (create, replace, delete).
- `Result<T>` — the operation produces a value (get, list, import/export).

Both expose `Succeeded`, which is `true` when `Error` is `null`.

## `Result`

| Member | Type | Description |
|---|---|---|
| `Error` | `Error?` | The failure, or `null` on success. |
| `Succeeded` | `bool` | `true` when `Error` is `null`. |
| `Success()` | static `Result` | Creates a successful result. |
| `Fail(Error error)` | static `Result` | Creates a failed result carrying `error`. |

## `Result<T>`

| Member | Type | Description |
|---|---|---|
| `Value` | `T` | The produced value. **`default(T)` when the operation failed.** |
| `Error` | `Error?` | The failure, or `null` on success. |
| `Succeeded` | `bool` | `true` when `Error` is `null`. |
| `Success(T value)` | static `Result<T>` | Creates a successful result carrying `value`. |
| `Fail(Error error)` | static `Result<T>` | Creates a failed result carrying `error` and `default(T)`. |

:::warning
`Result<T>` does not throw when you read `Value` after a failure — it returns `default(T)`, which is usually `null`.
Always branch on `Succeeded` before using the value.
:::

## Usage

```csharp showLineNumbers
using RA.Utilities.Yarp.UI.Services;

// A command: no value.
Result replace = await clusters.ReplaceAsync(clusterId, request, ct);

if (!replace.Succeeded)
    return Results.Problem(replace.Error!.Message);

// A query: value on success.
Result<IReadOnlyList<ClusterContract>> list = await clusters.ListAsync(ct);

if (!list.Succeeded)
    return Handle(list.Error!);

foreach (ClusterContract cluster in list.Value)
    Console.WriteLine(cluster.ClusterId);

// Pattern matching works because Succeeded and Value are properties.
string? first = list is { Succeeded: true, Value.Count: > 0 }
    ? list.Value[0].ClusterId
    : null;
```

## Design Notes

- Both types are `readonly record struct`, so results are allocation-free and compare by value.
- There is no `Exception` property. Unexpected infrastructure failures — such as a database constraint violation — throw
  and are not wrapped in a `Result`.
- Errors themselves are created with the static factories on [`Error`](./Error.md); services never require callers to
  construct one, except for tests.

## Related

- [`Error`](./Error.md) — the failure payload.
- [`ErrorKind`](./ErrorKind.md) — the failure categories.
- [Results overview](./index.mdx) — all result types at a glance.
