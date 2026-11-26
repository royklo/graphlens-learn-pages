---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-05-23T23:16:00.0000000Z
git_commit_id: 99f82957ea1f3b47bf1daa85e039a20cb1076ddc
---

# List daily summary - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of daily [insightSummary](resources/insightsummary) objects on apps registered in your tenant configured for Microsoft Entra External ID for customers.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Insights-UserMetric.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Insights-UserMetric.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Application Administrator
- Cloud Application Administrator
- Company Administrator
- Global Readers
- Reports Reader
- Security Administrator
- Security Operator
- Security Reader

## HTTP request

```http
GET /userInsights/daily/summary
```

## Optional query parameters

This method supports the `$filter` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [insightSummary](resources/insightsummary) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/userInsights/daily/summary
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.insightSummary)",
  "value": [
    {
      "id": "3",
      "factDate": "2023-09-23",
      "activeUsers": 1,
      "authenticationRequests": 4,
      "authenticationCompletions": 2,
      "securityTextRequests": 0,
      "securityTextCompletions": 0,
      "securityVoiceRequests": 0,
      "securityVoiceCompletions": 0,
      "os": "LINUX",
      "appId": "10e90284-3cc4-4f82-a641-55ee4068d633"
    },
    {
      "id": "2",
      "factDate": "2023-09-25",
      "activeUsers": 1,
      "authenticationRequests": 19,
      "authenticationCompletions": 7,
      "securityTextRequests": 0,
      "securityTextCompletions": 0,
      "securityVoiceRequests": 0,
      "securityVoiceCompletions": 0,
      "os": "WINDOWS",
      "appId": "193e5365-3872-4bc8-b32f-b7620ef9da0f"
    },
    {
      "id": "1",
      "factDate": "2023-09-26",
      "activeUsers": 2,
      "authenticationRequests": 1,
      "authenticationCompletions": 1,
      "securityTextRequests": 0,
      "securityTextCompletions": 0,
      "securityVoiceRequests": 0,
      "securityVoiceCompletions": 0,
      "os": "MACOS",
      "appId": "7e30b8ed-42a3-4d1f-89ad-14d4df3c9e52"
    }
  ]
}
```