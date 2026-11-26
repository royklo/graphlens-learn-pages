---
ms.date: 2026-04-15T00:00:00.0000000Z
updated_at: 2026-05-19T00:43:00.0000000Z
git_commit_id: 67692f869f779cc48863580541b30c47e36282bf
---

# List browseSessions - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of the [browseSessionBase](resources/browsesessionbase) objects and their properties.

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
GET /solutions/backupRestore/browseSessions
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [browseSessionBase](resources/browsesessionbase) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/v1.0/solutions/backupRestore/browseSessions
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
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#solutions/backupRestore/browseSessions",
  "value": [
    {
      "@odata.type": "#microsoft.graph.sharePointBrowseSession",
      "id": "ASAA3_9h-N8hJaHRT4L-FA4bBG-ttVmUEwbDuUeDxhm0oaOj1w",
      "restorePointDateTime": "2025-12-25T03:00:18Z",
      "status": "created",
      "createdDateTime": "2025-12-26T06:00:22Z",
      "expirationDateTime": "2025-12-29T06:00:20Z",
      "backupSizeInBytes": "454436",
      "siteId": "139459b5-c306-47b9-83c6-19b4a1a3a3d7"
    },
    {
      "@odata.type": "#microsoft.graph.oneDriveForBusinessBrowseSession",
      "id": "ASAA3_8kysv7AWN-Sb9JndIPy67ZWhpFmgIk2EKs05DqCIN25Q",
      "restorePointDateTime": "2025-12-26T03:00:56Z",
      "status": "created",
      "createdDateTime": "2025-12-26T05:56:03Z",
      "expirationDateTime": "2025-12-29T05:56:01Z",
      "backupSizeInBytes": "311659",
      "directoryObjectId": "9a451a5a-2402-42d8-acd3-90ea088376e5"
    },
    {
      "@odata.type": "#microsoft.graph.sharePointBrowseSession",
      "id": "ASAA3_-8mIMTToEDSJypqJz2TgGbtVmUEwbDuUeDxhm0oaOj1w",
      "restorePointDateTime": "2025-12-26T03:00:56Z",
      "status": "created",
      "createdDateTime": "2025-12-26T05:54:36Z",
      "expirationDateTime": "2025-12-29T05:54:35Z",
      "backupSizeInBytes": "454433",
      "siteId": "139459b5-c306-47b9-83c6-19b4a1a3a3d7"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/backuprestoreroot-list-browsesessions?view=graph-rest-beta&accept=text/markdown)
