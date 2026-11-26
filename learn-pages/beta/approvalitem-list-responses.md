---
ms.date: 2024-09-10T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List responses - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [approvalItemResponse](resources/approvalitemresponse) objects.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ApprovalSolution.Read | ApprovalSolution.ReadWrite, ApprovalSolutionResponse.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /solutions/approval/approvalItems/{approvalItemId}/responses
```

## Optional query parameters

This method supports the `$filter`, `$orderby`, `$count` and `$select`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [approvalItemResponse](resources/approvalitemresponse) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/approval/approvalItems/d3a7405e-452a-47e0-9c35-9335225ba55d/responses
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
  "@odata.context":"https://graph.microsoft.com/beta/$metadata#responses/$entity",
  "value":[
    {
      "id":"9d4c5640-1da7-4739-924f-d10b70c734c1",
      "response":"Approve",
      "comments":"Approve this request",
      "createdBy":{
          "user": {
              "displayName": "Jana Pihlak",
              "id": "f4d6b152-d3c6-4c27-9bc6-1cd5cdcb8473"
            }
      },
      "createdDateTime":"2022-04-12T20:51:19Z"
    },
    {
        "id": "d3a7405e-452a-47e0-9c35-9335225ba55d",
        "response":"Approve",
        "comments":"Approve this request",
        "createdBy":{
          "user": {
              "id": "39d1a7fb-5f54-4c89-b513-241683718c9b",
              "displayName": "Lilli Allik"
            }
        },
        "createdDateTime":"2022-04-12T20:51:19Z"
    }
  ]
}
```