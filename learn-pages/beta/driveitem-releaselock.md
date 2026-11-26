---
ms.date: 2026-05-14T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# driveItem: releaseLock - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Release the exclusive lock that the calling user currently holds on a file represented by a [driveItem](resources/driveitem). After successful release, the file is immediately available for other users to lock and modify.

Note

This API applies only to **driveItems** that represent files. Folders or other non-file **driveItems** can't be locked, so there's nothing to release. Requests that target a non-file **driveItem** are rejected with `400 Bad Request`.

Only the user who currently holds the lock can release it. The server identifies the lock from the file's current state (no lock identifier is required from the caller).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.ReadWrite | Files.ReadWrite.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Files.ReadWrite.All | Sites.ReadWrite.All |

Note

SharePoint Embedded requires the `FileStorageContainer.Selected` permission to access the content of the container. This permission is different from the ones mentioned previously. In addition to Microsoft Graph permissions, your app must have the necessary [container type permissions](/en-us/sharepoint/dev/embedded/development/auth#container-type-application-permissions) to call this API. For more information, see [SharePoint Embedded authentication and authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth).

## HTTP request

```http
POST /drives/{drive-id}/items/{item-id}/releaseLock
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method. The server determines the lock to release from the file's current lock state and the caller's identity.

## Response

If successful, this method returns a `204 No Content` response code. The lock is fully removed from the file and the file becomes available for other users to lock.

This method returns the following error response codes.

| HTTP code | Description |
| --- | --- |
| 400 | Bad request. The target **driveItem** isn't a file (for example, a folder). |
| 401 | Request lacks valid authentication credentials. |
| 403 | The caller doesn't have permission to release the lock on this file. |
| 404 | The **driveItem** wasn't found at the specified path. |
| 409 | The file isn't currently locked, or the caller isn't the lock owner. Use [lock](driveitem-lock) to acquire a lock first. |

For more information about how errors are returned, see [Error responses and resource types for differences between Microsoft Graph for Microsoft accounts and Microsoft Graph for work or school accounts](/en-us/graph/errors).

## Examples

The following example releases the lock the calling user currently holds on the file identified by `{item-id}`.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/drives/{drive-id}/items/{item-id}/releaseLock
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

## Remarks

- Only exclusive locks are currently supported.
- The caller must currently hold the lock. The server validates ownership by comparing the caller's identity against the lock owner recorded on the file. Other users that attempt to release the lock receive `409 Conflict`.
- After release, the file's lock state is cleared: a subsequent call to `GET /drives/{drive-id}/items/{item-id}?$select=lockInfo` returns the [lockInfo](resources/lockinfo) facet with **lockType**`none` and an empty **owners** array.
- Releasing a lock is immediate and final; there's no soft state to recover. To re-acquire the lock, use [lock](driveitem-lock).
- If the file isn't currently locked, the request fails with `409 Conflict`.