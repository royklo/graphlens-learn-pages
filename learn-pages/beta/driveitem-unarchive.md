---
ms.date: 2026-01-20T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 22750f6ff817fc0422906dab77de2c33619a4e12
---

# driveItem: unarchive - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Unarchive a [driveItem](resources/driveitem).

When unarchiving a single recently archived file, the file is unarchived immediately. Otherwise, the archived file starts the reactivation process.

Note

Unarchiving a driveItem file is not supported when the request includes the Prefer: respond-async header.

When unarchiving a folder using an asynchronous request, a [monitor URL](/en-us/graph/long-running-actions-overview) is returned in the response. Use the monitor URL to track progress until the operation completes.

Note

Unarchiving a driveItem folder is supported only when the request includes the Prefer: respond-async header

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.ReadWrite | Files.ReadWrite.All, Sites.FullControl.All, Sites.Manage.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Files.ReadWrite.All | Sites.FullControl.All, Sites.Manage.All, Sites.ReadWrite.All |

## HTTP request

```http
POST /drive/root/unarchive
POST /drives/{drivesId}/root/unarchive
POST /shares/{sharesId}/root/unarchive
POST /drives/{drivesId}/items/{driveItemId}/unarchive
POST /drive/items/{driveItemId}/unarchive
POST /shares/{sharesId}/driveItem/unarchive
POST /drive/bundles/{driveItemId}/unarchive
POST /drive/special/{driveItemId}/unarchive
POST /drive/following/{driveItemId}/unarchive
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Prefer | respond-async. Indicates that the request is an async request. Optional. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `200 OK` response code for a [driveItem](resources/driveitem) file. The response body will include the driveItem’s metadata, with the archiveStatus property included under the [FileFacet](resources/file).

Otherwise, if successful, this action returns a `202 Accepted` response code, with a monitor URI, for a [driveItem](resources/driveitem) folder.

## Examples

### Example 1: Unarchive driveItem file

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/drives/b!fMInbiL5dkK51VbATG0ddrCg6AJpEj9Lm4uGj5HgEi4guyuYp4W5SbH4dPfXTbCF/items/014Y52UITTNSVUQI43PZBJMKLAY6LJBUVE/unarchive
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "file": {
        "archiveStatus": "reactivating",
        "hashes": {
            "quickXorHash": "Sy2meSLBupGTGjRSLAv3LPpWqwo="
        },
        "mimeType": "text/plain"
    }
}
```

### Example 2: Unarchive driveItem folder

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/drives/b!fMInbiL5dkK51VbATG0ddrCg6AJpEj9Lm4uGj5HgEi4guyuYp4W5SbH4dPfXTbCF/items/014Y52UITTNSVUQI43PZBJMKLAY6LJBUVE/unarchive
Prefer: respond-async
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 202 Accepted
Location: https://graph.microsoft.com/monitor/4A3407B5-88FC-4504-8B21-0AABD3412717
```