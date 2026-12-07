---
ms.date: 2026-02-27T00:00:00.0000000Z
updated_at: 2026-04-15T04:41:00.0000000Z
git_commit_id: 6aa6205757d4f15507375c60f4a442f6a2381b9a
---

# Delete permission from a fileStorageContainerType - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a user [permission](resources/permission) from a [fileStorageContainerType](resources/filestoragecontainertype) by deleting the specified permission resource. Only existing owners (users with the `owner` role in the **permissions** collection of the container type), SharePoint Embedded Administrators, or Global Administrators can remove permissions.

Owners can remove other owners' permissions but can't remove their own permission. To remove their own permission, an owner must be a SharePoint Embedded Administrator or Global Administrator.

Note

- Guest users can't be recipients of container type permissions.
- Guest users can't perform this operation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainerType.Manage.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
DELETE /storage/fileStorage/containerTypes/{fileStorageContainerTypeId}/permissions/{permissionId}
```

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

The following example shows a request to remove a permission from a container type.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/storage/fileStorage/containerTypes/de988700-d700-020e-0a00-0831f3042f00/permissions/b3duZXJfMTExMTExMTEtMTExMS0xMTExLTExMTEtMTExMTExMTExMTEx
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```