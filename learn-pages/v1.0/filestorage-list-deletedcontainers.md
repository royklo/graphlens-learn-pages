---
ms.date: 2025-11-12T00:00:00.0000000Z
updated_at: 2026-04-17T00:35:00.0000000Z
git_commit_id: b74c150a3afded0f475b5fc8186f8276f09d4b7a
---

# List deleted fileStoageContainers - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Retrieve the list of [fileStorageContainer](resources/filestoragecontainer) objects from the deleted container collection.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainer.Selected | FileStorageContainer.Manage.All |
| Delegated (personal Microsoft account) | FileStorageContainer.Selected | Not available. |
| Application | FileStorageContainer.Selected | Not available. |

## HTTP request

```http
GET /storage/fileStorage/deletedContainers?$filter=containerTypeId eq {containerTypeId}
```

## Query parameters

This method requires the `containerTypeId` parameter. It supports OData skip-top paging and the `$orderBy` and `$filter` query parameters, but doesn't support the `$expand` query parameter.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [fileStorageContainer](resources/filestoragecontainer) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET  https://graph.microsoft.com/v1.0/storage/fileStorage/deletedContainers?$filter=containerTypeId eq e2756c4d-fa33-4452-9c36-2325686e1082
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
      "@odata.type": "#microsoft.graph.fileStorageContainer",
      "id": "b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z",
      "displayName": "My File Storage Container",
      "createdDateTime": "2021-11-24T15:41:52.347Z"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/filestorage-list-deletedcontainers?view=graph-rest-beta&accept=text/markdown)
