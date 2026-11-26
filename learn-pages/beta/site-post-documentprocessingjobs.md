---
ms.date: 2024-08-06T00:00:00.0000000Z
updated_at: 2025-12-22T21:47:00.0000000Z
git_commit_id: 6fa75d5c15ed916457f1326a1b61647215e58988
---

# Create documentProcessingJob - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [documentProcessingJob](resources/documentprocessingjob) object. The document processing job queues a document, or all documents in a folder, for processing by the applied content models.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.Manage.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.Manage.All | Not available. |

## HTTP request

```http
POST /sites/{sitesId}/documentProcessingJobs
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [documentProcessingJob](resources/documentprocessingjob) object.

You can specify the following properties when you create a **documentProcessingJob**.

| Property | Type | Description |
| --- | --- | --- |
| jobType | documentProcessingJobType | The document processing job type. The possible values are: `File`, `Folder`. Optional. |
| status | documentProcessingJobStatus | The document processing job status. The possible values are: `inProgress`, `completed`, `failed`, `notStarted`. Typically when a job is created, its initial status is `notStarted`. Optional. |
| createdDateTime | DateTimeOffset | Date and time of item creation. Read-only. Optional. |
| listItemUniqueId | String | The unique ID of the file or folder to process. To get the unique ID, use the [GET driveItem](resources/driveitem) method and read the [sharepointIds](resources/sharepointids) property. |

## Response

If successful, this method returns a `201 Created` response code and a [documentProcessingJob](resources/documentprocessingjob) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/sites/ede4bb84-6c94-4c39-8acf-3d9dbb667fba/documentProcessingJobs
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.documentProcessingJob",
  "jobType": "File",
  "listItemUniqueId": "5955b119-99c1-4af9-97ed-3449e02de6f1",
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
  "id": "11f99394-e5eb-45e9-b478-7c83eaeda224",
  "jobType": "File",
  "status": "notStarted",
  "createdDateTime": "2023-06-23T22:03:47",
  "listItemUniqueId": "5955b119-99c1-4af9-97ed-3449e02de6f1",
}
```