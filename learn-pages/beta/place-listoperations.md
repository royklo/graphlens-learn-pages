---
ms.date: 2025-11-10T00:00:00.0000000Z
updated_at: 2026-06-30T00:35:00.0000000Z
git_commit_id: d8cd82aa67ed1ebd0f2b69fc7da6f0169454fa89
---

# place: listOperations - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all existing [placeOperation](resources/placeoperation) objects. This API doesn't return operation details.

Note

The following aspects apply when you work with this API:

- Operations are retained for 15 days from creation.
- This API has a throttling limit of three calls per second. For more information, see [Microsoft Graph service-specific throttling limits](/en-us/graph/throttling-limits).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Place.Read.All | Place.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Place.Read.All | Place.ReadWrite.All |

## HTTP request

```http
GET /places/listOperations
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a collection of [placeOperation](resources/placeoperation) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/places/listOperations
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "id": "15cc23bd-f215-42bf-92ad-bb84fbcd6606",
      "status": "partiallySucceeded",
      "progress": {
        "totalPlaceCount": 3,
        "succeededPlaceCount": 1,
        "failedPlaceCount": 2
      }
    },
    {
      "id": "0f5d3cc5-d1bd-4cba-9b0e-e9ad68527ab5",
      "status": "succeeded",
      "progress": {
        "totalPlaceCount": 9,
        "succeededPlaceCount": 9,
        "failedPlaceCount": 0
      }
    }
  ]
}
```