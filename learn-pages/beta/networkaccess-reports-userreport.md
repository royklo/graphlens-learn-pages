---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-03-25T18:45:00.0000000Z
git_commit_id: 7c59bd31ac5e2c097f080a85664a74ccc5173173
---

# reports: userReport - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a report of all [users](resources/networkaccess-user) who had network traffic that Global Secure Access captured during a specified time period.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccessPolicy.Read.All | NetworkAccessPolicy.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccessRoot/reports/userReport(startDateTime={startDateTime},endDateTime={endDateTime})
```

## Function parameters

In the request URL, provide the following query parameters with values. The following table shows the parameters that can be used with this function.

| Parameter | Type | Description |
| --- | --- | --- |
| startDateTime | DateTimeOffset | The date and time when the reporting period begins. |
| endDateTime | DateTimeOffset | The date and time when the reporting period ends. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [microsoft.graph.networkaccess.user](resources/networkaccess-user) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkaccess/reports/userReport(startDateTime=2023-08-20T12:12:59.076Z, endDateTime=2023-08-21T12:12:59.076Z) 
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
  "@odata.context":"https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.networkaccess.user)",
  "value":[
     {
        "displayName":"John Doe",
        "userPrincipalName":"johndoe@contosonow.com",
        "userType":"member",
        "userId":"253ba0d4-b3b0-4825-8cd8-0f5338fade6a",
        "trafficType":"microsoft365",
        "lastAccessDateTime":"2023-08-09T13:20:04Z"
     },
     {
        "displayName":"John Doe",
        "userPrincipalName":"johndoe@contosonow.com",
        "userType":"member",
        "userId":"253ba0d4-b3b0-4825-8cd8-0f5338fade6a",
        "trafficType":"private",
        "lastAccessDateTime":"2023-08-09T13:20:04Z"
     },
     {
        "displayName":"John Doe",
        "userPrincipalName":"johndoe@contosonow.com",
        "userType":"member",
        "userId":"253ba0d4-b3b0-4825-8cd8-0f5338fade6a",
        "trafficType":"internet",
        "lastAccessDateTime":"2023-08-09T13:20:04Z"
     }
  ]
}
```