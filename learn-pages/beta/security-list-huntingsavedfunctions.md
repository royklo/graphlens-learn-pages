---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# List huntingSavedFunctions - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [huntingSavedFunction](resources/security-huntingsavedfunction) objects accessible to the caller. The collection contains saved-function metadata without **body**. To retrieve a function's Kusto Query Language (KQL) body before editing, [get the function by ID](security-huntingsavedfunction-get).

Delegated calls respect the signed-in user's existing Defender hunting access. Application-only callers can retrieve only shared organizational functions.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatHunting.Read.All | ThreatHunting.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatHunting.Read.All | ThreatHunting.ReadWrite.All |

## HTTP request

```http
GET /security/huntingSavedFunctions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.huntingSavedFunction](resources/security-huntingsavedfunction) objects in the response body. The response omits each function's **body**.

## Examples

### Request

```http
GET https://graph.microsoft.com/beta/security/huntingSavedFunctions
```

### Response

The response might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.huntingSavedFunction",
      "id": "function-001",
      "functionType": "defenderSavedFunction",
      "name": "RecentProcessEvents",
      "path": "Endpoint",
      "description": "Returns process events from the past day.",
      "isShared": true,
      "isReadOnly": false,
      "lastModifiedDateTime": "2026-11-05T07:00:00Z"
    }
  ]
}
```