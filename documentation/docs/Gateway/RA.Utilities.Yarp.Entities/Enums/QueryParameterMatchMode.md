---
sidebar_position: 23
---

```bash
Namespace: RA.Utilities.Yarp.Entities.Enums
```

# QueryParameterMatchMode

How query parameter values are compared by
[RouteQueryParameterEntity](../Entities/RouteQueryParameterEntity.md).

## Values

| Value | Numeric | Description |
|---|---|---|
| `Exact` | 0 | The value must match in its entirety. Default. |
| `Contains` | 1 | The value must contain the configured substring. |
| `NotContains` | 2 | The value must not match any configured value. |
| `Prefix` | 3 | The value must match by prefix. |
| `Exists` | 4 | The parameter must exist with a non-empty value. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities.Enums;

var mode = QueryParameterMatchMode.Prefix;
```
