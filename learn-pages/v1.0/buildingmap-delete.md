---
ms.date: 2025-11-11T00:00:00.0000000Z
updated_at: 2026-08-03T15:31:00.0000000Z
git_commit_id: 8c35c6f6a5f28b95d654ade1c3f5af8dbfee2b3b
---

# Delete buildingMap - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Delete the [map](resources/buildingmap) of a specific building.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Place.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Place.ReadWrite.All | Not available. |

Note

The Exchange Admin role is required to delete a **buildingMap**.

## HTTP request

```http
DELETE /places/{buildingPlaceId}/microsoft.graph.building/map
```

> 
> **Note:**`{buildingPlaceId}` is the unique **placeId** of the [building](resources/building) linked to this map in Places.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/v1.0/places/30ca79af-ecb7-46c2-a14b-afe264a91543/microsoft.graph.building/map
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/buildingmap-delete?view=graph-rest-beta&accept=text/markdown)
