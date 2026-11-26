---
ms.date: 2017-09-10T00:00:00.0000000Z
updated_at: 2025-07-25T00:51:00.0000000Z
git_commit_id: 37eede19e61d62038c28bfc0cb55f6bdbf38cc97
---

# Remove access to an item - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Remove access to a [driveItem](resources/driveitem).

Only sharing permissions that **aren't** inherited can be deleted. The **inheritedFrom** property must be `null`.

Important

In SharePoint Embedded, permissions added to a [fileStorageContainer](resources/filestoragecontainer) can't be removed from its [driveItem](resources/driveitem) objects, which means that users and groups with container permissions have access to all items in that container.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.ReadWrite | Files.ReadWrite.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Files.ReadWrite | Files.ReadWrite.All |
| Application | Files.ReadWrite.All | Sites.ReadWrite.All |

## HTTP request

```http
DELETE /drives/{drive-id}/items/{item-id}/permissions/{perm-id}
DELETE /groups/{group-id}/drive/items/{item-id}/permissions/{perm-id}
DELETE /me/drive/items/{item-id}/permissions/{perm-id}
DELETE /sites/{site-id}/drive/items/{item-id}/permissions/{perm-id}
DELETE /users/{user-id}/drive/items/{item-id}/permissions/{perm-id}
```

## Optional request headers

| Name | Type | Description |
| --- | --- | --- |
| if-match | string | If this request header is included and the eTag (or cTag) provided doesn't match the current tag on the item, a `412 Precondition Failed` response is returned and the item isn't deleted. |

## Response

If successful, this method returns `204 No Content` response code.

## Example

This example removes the permission identified as {perm-id} from the item {item-id} in the current user's OneDrive.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/drive/items/{item-id}/permissions/{perm-id}
```

---

### Response

```http
HTTP/1.1 204 No Content
```

## Remarks

- [Drives](resources/drive) with a **driveType** of `personal` (OneDrive Personal) can't create or modify permissions on the root **driveItem**.

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/permission-delete?view=graph-rest-1.0&accept=text/markdown)
