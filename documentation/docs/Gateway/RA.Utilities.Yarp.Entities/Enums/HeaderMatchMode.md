---
sidebar_position: 22
---

```bash
Namespace: RA.Utilities.Yarp.Entities.Enums
```

# HeaderMatchMode

How header values are compared by [RouteHeaderEntity](../Entities/RouteHeaderEntity.md).

## Values

| Value | Numeric | Description |
|---|---|---|
| `ExactHeader` | 0 | A header with the given name must match in its entirety. Default. |
| `HeaderPrefix` | 1 | A header with the given name must match by prefix. |
| `Contains` | 2 | A header with the given name must contain one of the values. |
| `NotContains` | 3 | No header with the given name may contain any of the values. |
| `Exists` | 4 | The header must exist with a non-empty value. |
| `NotExists` | 5 | The header must not exist. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities.Enums;

var mode = HeaderMatchMode.HeaderPrefix;
```
