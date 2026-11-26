---
ms.date: 2026-04-15T00:00:00.0000000Z
updated_at: 2026-05-19T00:43:00.0000000Z
git_commit_id: 67692f869f779cc48863580541b30c47e36282bf
---

# Create oneDriveForBusinessBrowseSession - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Create a new [oneDriveForBusinessBrowseSession](resources/onedriveforbusinessbrowsesession) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BackupRestore-Restore.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BackupRestore-Restore.ReadWrite.All | Not available. |

Note

In the delegated flow, only users with the *SharePoint Backup Administrator* role can access this API.

## HTTP request

```http
POST /solutions/backupRestore/oneDriveForBusinessBrowseSessions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [oneDriveForBusinessBrowseSession](resources/onedriveforbusinessbrowsesession) object.

You can specify the following properties when you create a **oneDriveForBusinessBrowseSession**.

| Property | Type | Description |
| --- | --- | --- |
| restorePointId | String | The ID of the [restorePoint](resources/restorepoint) on which the user wants to create a browse session. Required. |

## Response

If successful, this method returns a `201 Created` response code and an [oneDriveForBusinessBrowseSession](resources/onedriveforbusinessbrowsesession) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/solutions/backupRestore/oneDriveForBusinessBrowseSessions
Content-Type: application/json

{
  "restorePointId": "TXpSbE5HUXpNR1l0TldZMFlpMDBNMk16TFdFeFl6WXRZall3TTJFeFl6Sm1OV000WHpFPV8xNzQ5NTY3MDAwXzE0XzE="
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#solutions/backupRestore/oneDriveForBusinessBrowseSessions/$entity",
    "id": "m_RtZ8BiiUXOK69cuN6gwubfm9_yeVlDg8s6hci01_cVOAE",
    "restorePointDateTime": "2026-01-18T03:00:15Z",
    "status": "created",
    "createdDateTime": "2026-01-20T10:42:27Z",
    "expirationDateTime": "2026-01-23T10:42:24Z",
    "backupSizeInBytes": "584316",
    "directoryObjectId": "f3846f8d-80a6-4480-ae20-5966ebdf2009"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/backuprestoreroot-post-onedriveforbusinessbrowsesessions?view=graph-rest-beta&accept=text/markdown)
