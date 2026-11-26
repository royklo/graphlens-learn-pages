---
ms.date: 2024-12-11T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# Get siteRestoreArtifactsBulkAdditionRequest - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a [siteRestoreArtifactsBulkAdditionRequest](resources/siterestoreartifactsbulkadditionrequest) object by its **id**, associated with a [sharePointRestoreSession](resources/sharepointrestoresession).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BackupRestore-Restore.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BackupRestore-Restore.Read.All | Not available. |

## HTTP request

```http
GET /solutions/backupRestore/sharePointRestoreSessions/{sharePointRestoreSessionId}/siteRestoreArtifactsBulkAdditionRequests/{siteRestoreArtifactsBulkAdditionRequestId}
```

## Optional query parameters

This method doesn't support the [OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [siteRestoreArtifactsBulkAdditionRequest](resources/siterestoreartifactsbulkadditionrequest) object in the response body.

For a list of possible error responses, see [Backup Storage API error responses](/en-us/graph/backup-storage-error-codes).

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/solutions/backupRestore/sharePointRestoreSessions/89ca51b1-b0a5-4555-a8f3-ad95afcf867d/siteRestoreArtifactsBulkAdditionRequests/b246ac99-4184-48ed-b7ff-9c2a7af69757
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#solutions/backupRestore/sharePointRestoreSessions('f25015f4-6bb2-46cb-b800-a8ec86a02815')/siteRestoreArtifactsBulkAdditionRequests",
  "value": [
    {
      "id": "7ab93651-5029-4fcd-b263-5dcabad61e8d",
      "destinationType": "new",
      "tags": "fastRestore",
      "restorePointPreference": "latest",
      "displayName": "spo-BulkRestoreArtifacts",
      "status": "completedWithErrors",
      "createdDateTime": "2024-12-04T09:22:34.5159056Z",
      "lastModifiedDateTime": "2024-12-04T09:25:30.2641799Z",
      "siteWebUrls": [],
      "protectionTimePeriod": {
        "startDateTime": "2024-01-01T00:00:00Z",
        "endDateTime": "2024-01-08T00:00:00Z"
      },
      "createdBy": {
        "user": {
          "identity": "6f707fc8-0250-4fd5-89b5-c0312bea7460"
        }
      },
      "lastModifiedBy": {
        "user": {
          "identity": "6f707fc8-0250-4fd5-89b5-c0312bea7460"
        }
      },
      "error": {
        "code": "BulkRestoreArtifactsNotFound",
        "message": "Bulk Restore Artifacts not found",
        "details": [
          {
            "code": "SiteUrlNotFound",
            "message": "Site url 'https://contoso.com' could not be resolved",
            "target": "https://contoso.com"
          }
        ]
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/siterestoreartifactsbulkadditionrequest-get?view=graph-rest-1.0&accept=text/markdown)
