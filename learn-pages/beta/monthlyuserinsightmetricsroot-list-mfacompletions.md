---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List monthly mfaCompletions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of monthly [MFA completions](resources/mfacompletionmetric) on apps registered in your tenant configured for Microsoft Entra External ID for customers.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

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
GET /reports/userInsights/monthly/mfaCompletions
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

If successful, this method returns a `200 OK` response code and a collection of [mfaCompletionMetric](resources/mfacompletionmetric) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/userInsights/monthly/mfaCompletions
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.mfaCompletionMetric)",
  "value": [
    {
      "id": "8",
      "factDate": "2023-07-01",
      "mfaMethod": "PhoneAppNotification",
      "successCount": 6,
      "attemptsCount": 6,
      "os": "Windows",
      "appId": "c44d4083-3bb0-49d1-b47d-974f53cbbf3e"
    },
    {
      "id": "7",
      "factDate": "2023-07-01",
      "mfaMethod": "PhoneAppNotification",
      "successCount": 3,
      "attemptsCount": 4,
      "os": "OSX",
      "appId": "c44d4083-3bb0-49d1-b47d-974f53cbbf3e"
    },
    {
      "id": "6",
      "factDate": "2023-08-01",
      "mfaMethod": "PhoneAppOTP",
      "successCount": 1,
      "attemptsCount": 1,
      "os": "Windows",
      "appId": "c44d4083-3bb0-49d1-b47d-974f53cbbf3e"
    }
  ]
}
```