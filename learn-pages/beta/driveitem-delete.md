---
ms.date: 2025-06-18T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Delete a file or folder - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [DriveItem](resources/driveitem) by using its ID or path. Deleting items using this method moves the items to the recycle bin instead of permanently deleting the item.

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

Note

SharePoint Embedded requires the `FileStorageContainer.Selected` permission to access the content of the container. This permission is different from the ones mentioned previously. In addition to Microsoft Graph permissions, your app must have the necessary [container type permissions](/en-us/sharepoint/dev/embedded/development/auth#container-type-application-permissions) to call this API. For more information, see [SharePoint Embedded authentication and authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth).

## HTTP request

```http
DELETE /drives/{drive-id}/items/{item-id}
DELETE /groups/{group-id}/drive/items/{item-id}
DELETE /me/drive/items/{item-id}
DELETE /sites/{siteId}/drive/items/{itemId}
DELETE /users/{userId}/drive/items/{itemId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| if-match | String. Optional. If this request header is included and the eTag (or cTag) provided doesn't match the current tag on the item, a `412 Precondition Failed` response is returned and the item isn't deleted. |
| prefer | String. Optional. A value of `bypass-shared-lock` bypasses any shared locks on the driveItem (for example, from a coauthoring session). A value of `bypass-checked-out` bypasses the checkout condition on the driveItem. Multiple comma-separated values are allowed. |

## Example

The following example shows how to call this API.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/drive/items/{item-id}
```

---

## Response

The following example shows the response. If successful, this call returns a `204 No Content` response to indicate that resource was deleted and there was nothing to return.

```http
HTTP/1.1 204 No Content
```

### Error responses

See [Error responses](/en-us/graph/errors) for more info about how errors are returned.

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/driveitem-delete?view=graph-rest-1.0&accept=text/markdown)
