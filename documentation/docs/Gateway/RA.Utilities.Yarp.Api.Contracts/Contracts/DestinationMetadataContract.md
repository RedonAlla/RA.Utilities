---
sidebar_position: 8
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# DestinationMetadataContract

Describes the value of a destination metadata entry. The entry's key is supplied separately — by the containing
payload or the API route that identifies the entry — so this contract carries only the value.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Value` | `string` | Yes | The metadata value. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Value` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Value` | No package-level length limit. | Not enforced |

No package validator covers `DestinationMetadataContract`; the contract relies on `System.Text.Json` for the required member.
