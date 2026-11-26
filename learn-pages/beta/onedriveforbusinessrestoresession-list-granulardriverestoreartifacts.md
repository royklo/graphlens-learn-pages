---
ms.date: 2025-09-23T00:00:00.0000000Z
updated_at: 2026-07-01T00:38:00.0000000Z
git_commit_id: a8a19854e5872945f1385fd288c1b1b8f6d17087
---

# List granularDriveRestoreArtifacts - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [granularDriveRestoreArtifact](resources/granulardriverestoreartifact) objects and their properties.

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
GET /solutions/backupRestore/oneDriveForBusinessRestoreSessions/{oneDriveForBusinessRestoreSessionId}/granularDriveRestoreArtifacts
```

## Optional query parameters

This method doesn't support query parameters.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [granularDriveRestoreArtifact](resources/granulardriverestoreartifact) objects in the response body.

## Examples

### Example 1: List granular drive restore artifacts

The following example shows how to get a list of [granular drive restore artifacts](resources/granulardriverestoreartifact).

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/backupRestore/oneDriveForBusinessRestoreSessions/01b9d504-a6a4-464b-b2e1-0085d9fab651/granularDriveRestoreArtifacts
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#solutions/backupRestore/oneDriveForBusinessRestoreSessions('01b9d504-a6a4-464b-b2e1-0085d9fab651')/granularDriveRestoreArtifacts",
  "value": [
    {
      "id": "f3846f8d-80a6-4480-ae20-5966ebdf2009,26380145-c085-4772-b5ef-94de6bc9447e,3be2f282-276a-4a1a-8db0-8bf0849df84d,292dcd7d-b1c3-40e5-afc3-7c10503a0eac",
      "browseSessionId": "m_RtZ8BiiUXOK69cuN6gwubfm9_yeVlDg8s6hci01_cVOAE",
      "restoredItemKey": "",
      "webUrl": "",
      "restoredItemPath": "",
      "restoredItemWebUrl": "",
      "status": "added",
      "restorePointDateTime": "0001-01-01T00:00:00Z",
      "startDateTime": "0001-01-01T00:00:00Z",
      "completionDateTime": "0001-01-01T00:00:00Z",
      "destinationType": "inPlace",
      "directoryObjectId": "f3846f8d-80a6-4480-ae20-5966ebdf2009"
    },
    {
      "id": "f3846f8d-80a6-4480-ae20-5966ebdf2009,26380145-c085-4772-b5ef-94de6bc9447e,3be2f282-276a-4a1a-8db0-8bf0849df84d,8d1ba53f-986a-409f-bf90-3bf55dbd7526",
      "browseSessionId": "m_RtZ8BiiUXOK69cuN6gwubfm9_yeVlDg8s6hci01_cVOAE",
      "restoredItemKey": "",
      "webUrl": "",
      "restoredItemPath": "",
      "restoredItemWebUrl": "",
      "status": "unknown",
      "restorePointDateTime": "0001-01-01T00:00:00Z",
      "startDateTime": "0001-01-01T00:00:00Z",
      "completionDateTime": "0001-01-01T00:00:00Z",
      "destinationType": "inPlace",
      "directoryObjectId": "f3846f8d-80a6-4480-ae20-5966ebdf2009"
    }
  ]
}
```

### Example 2: List granular drive restore artifacts with a failed artifact

The following example shows how to get a list of [granular drive restore artifacts](resources/granulardriverestoreartifact) that includes a failed artifact with error details.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/backupRestore/oneDriveForBusinessRestoreSessions/01b9d504-a6a4-464b-b2e1-0085d9fab651/granularDriveRestoreArtifacts
```

---

#### Response

The following example shows the response with a failed artifact that includes error details.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#solutions/backupRestore/oneDriveForBusinessRestoreSessions('01b9d504-a6a4-464b-b2e1-0085d9fab651')/granularDriveRestoreArtifacts",
  "value": [
    {
      "id": "f3846f8d-80a6-4480-ae20-5966ebdf2009,26380145-c085-4772-b5ef-94de6bc9447e,3be2f282-276a-4a1a-8db0-8bf0849df84d,292dcd7d-b1c3-40e5-afc3-7c10503a0eac",
      "browseSessionId": "m_RtZ8BiiUXOK69cuN6gwubfm9_yeVlDg8s6hci01_cVOAE",
      "restoredItemKey": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "webUrl": "https://contoso-my.sharepoint.com/personal/user1_contoso_com/Documents/Report.docx",
      "restoredItemPath": "/personal/user1_contoso_com/Documents",
      "restoredItemWebUrl": "https://contoso-my.sharepoint.com/personal/user1_contoso_com/Documents-restore/Report.docx",
      "status": "succeeded",
      "destinationType": "new",
      "restorePointDateTime": "2024-06-01T00:00:00Z",
      "startDateTime": "2024-06-02T10:00:00Z",
      "completionDateTime": "2024-06-02T10:30:00Z",
      "directoryObjectId": "f3846f8d-80a6-4480-ae20-5966ebdf2009",
      "error": null
    },
    {
      "id": "f3846f8d-80a6-4480-ae20-5966ebdf2009,26380145-c085-4772-b5ef-94de6bc9447e,3be2f282-276a-4a1a-8db0-8bf0849df84d,8d1ba53f-986a-409f-bf90-3bf55dbd7526",
      "browseSessionId": "m_RtZ8BiiUXOK69cuN6gwubfm9_yeVlDg8s6hci01_cVOAE",
      "restoredItemKey": "",
      "webUrl": "https://contoso-my.sharepoint.com/personal/user1_contoso_com/Documents/Archive.zip",
      "restoredItemPath": "",
      "restoredItemWebUrl": "",
      "status": "failed",
      "destinationType": "new",
      "restorePointDateTime": "2024-06-01T00:00:00Z",
      "startDateTime": "2024-06-02T10:00:00Z",
      "completionDateTime": "2024-06-02T10:15:00Z",
      "directoryObjectId": "f3846f8d-80a6-4480-ae20-5966ebdf2009",
      "error": {
        "code": "Unknown",
        "message": "The restore operation for this item encountered an error. Please retry the operation.",
        "details": [],
        "innerError": null
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/onedriveforbusinessrestoresession-list-granulardriverestoreartifacts?view=graph-rest-1.0&accept=text/markdown)
