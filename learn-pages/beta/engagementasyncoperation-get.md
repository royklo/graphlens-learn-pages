---
ms.date: 2024-06-11T00:00:00.0000000Z
updated_at: 2025-09-17T00:52:00.0000000Z
git_commit_id: b9a10baf12bf9ad45bf4464fd1e50fb2962e3fdd
---

# Get engagementAsyncOperation - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get an [engagementAsyncOperation](resources/engagementasyncoperation) to track a long-running operation request.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Community.Read.All | Community.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Community.Read.All | Community.ReadWrite.All, EngagementConversation.Migration.All |

## HTTP request

```http
GET /employeeExperience/engagementAsyncOperations/{engagementAsyncOperationId}
```

## Optional query parameters

This method supports the `$select`[OData query parameter](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and an [engagementAsyncOperation](resources/engagementasyncoperation) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/employeeExperience/engagementAsyncOperations/a6fdce1-c261-48bc-89de-1cfef658c0d5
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
  "@odata.context": "https://graph.microsoft.com/beta/employeeExperience/engagementAsyncOperations/$entity",
  "id": "eyJfdHlwZSI6IkxvbmdSdW5uaW5nT3BlcmF0aW9uIiwiaWQiOiI0ZmVhMjE5Ni0yZTRjLTQ4MzctYTlhNi1iMTVjOTBhNTM2ODkiLCJvcGVyYXRpb24iOiJDcmVhdGVDb21tdW5pdHkifQ",
  "createdDateTime": "2023-12-06T09:42:54.367629-08:00", 
  "lastActionDateTime": "2023-12-06T09:42:54.367663-08:00",
  "status": "succeeded",
  "statusDetail": null,
  "resourceLocation": "https://graph.microsoft.com/beta/employeeExperience/communities('eyXxdHlwZSI6Ikdyb3VwIiwiaABCDiI4MzIxMjc1In0')",
  "operationType": "createCommunity",
  "resourceId": "eyXxdHlwZSI6Ikdyb3VwIiwiaABCDiI4MzIxMjc1In0"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/engagementasyncoperation-get?view=graph-rest-1.0&accept=text/markdown)
