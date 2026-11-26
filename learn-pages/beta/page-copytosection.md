---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# page: copyToSection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Copy a page to a specific section.

For copy operations, you follow an asynchronous calling pattern: First call the Copy action, and then poll the operation endpoint for the result.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Notes.Create | Notes.ReadWrite, Notes.ReadWrite.All |
| Delegated (personal Microsoft account) | Notes.Create | Notes.ReadWrite |
| Application | Notes.ReadWrite.All | Not available. |

## HTTP request

```http
POST /me/onenote/pages/{id}/copyToSection
POST /users/{id | userPrincipalName}/onenote/pages/{id}/copyToSection
POST /groups/{id}/onenote/pages/{id}/copyToSection
POST /sites/{id}/onenote/pages/{id}/copyToSection
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | string | application/json |

## Request body

In the request body, provide a JSON object that contains the parameters that your operation needs.

| Parameter | Type | Description |
| --- | --- | --- |
| siteCollectionId | String | The id of the SharePoint site to copy to. Use only when copying to a SharePoint site. |
| siteId | String | The id of the SharePoint web to copy to. Use only when copying to a SharePoint site. |
| groupId | String | The id of the group to copy to. Use only when copying to a Microsoft 365 group. |
| id | String | Required. The id of the destination section. |

## Response

If successful, this method returns a `202 Accepted` response code and an `Operation-Location` header. Poll the Operation-Location endpoint to [get the status of the copy operation](onenoteoperation-get).

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/onenote/pages/{id}/copyToSection
Content-type: application/json

{
  "id": "id-value",
  "groupId": "groupId-value"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 202 Accepted
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/page-copytosection?view=graph-rest-1.0&accept=text/markdown)
