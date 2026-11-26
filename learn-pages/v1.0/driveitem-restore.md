---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-10-22T01:35:00.0000000Z
git_commit_id: 7125ceb039ece6160d2d575d28501d9041bce84a
---

# driveItem: restore - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Restore a deleted [driveItem](resources/driveitem) that is currently in the [recycle bin](resources/recyclebin).

Important

This functionality is currently only available for OneDrive Personal.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Files.ReadWrite.All | Not available. |
| Application | Files.ReadWrite.All | Not available. |

## HTTP request

```http
POST /me/drive/items/{item-id}/restore
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| parentReference | [ItemReference](resources/itemreference) | Optional. Reference to the parent item the deleted item will be restored to. |
| name | String | Optional. The new name for the restored item. If this isn't provided, the same name will be used as the original. |

## Response

If successful, this method returns a `200 OK` response code and the restored [driveItem](resources/driveitem) object in the response body.

## Examples

The following example shows how to call this API.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/me/drive/items/{item-id}/restore
Content-type: application/json

{
  "parentReference": {
    "id": "String",
  },
  "name": "String"
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "1312abc!1231",
  "name": "new-restored-item-name.txt",
  "size": 19121,
  "lastModifiedDateTime": "2017-12-12T10:40:59Z"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/driveitem-restore?view=graph-rest-beta&accept=text/markdown)
