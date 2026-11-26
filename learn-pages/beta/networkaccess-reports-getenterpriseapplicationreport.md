---
ms.date: 2025-08-11T00:00:00.0000000Z
updated_at: 2026-03-25T18:45:00.0000000Z
git_commit_id: 7c59bd31ac5e2c097f080a85664a74ccc5173173
---

# reports: getEnterpriseApplicationReport - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a collection of [enterprise application reports](resources/networkaccess-enterpriseapplicationreport) based on aggregated traffic logs for a specified time period in Global Secure Access.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess.Read.All | NetworkAccess.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.Read.All | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/reports/getEnterpriseApplicationReport(startDateTime={startDateTime},endDateTime={endDateTime})
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| startDateTime | DateTimeOffset | The date and time when the reporting period begins. |
| endDateTime | DateTimeOffset | The date and time when the reporting period ends. |
| userId | String | Optional. Identifier of the user that is used to filter the enterprise application report to apps accessed only by this user. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [microsoft.graph.networkaccess.enterpriseApplicationReport](resources/networkaccess-enterpriseapplicationreport) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/reports/getEnterpriseApplicationReport(startDateTime={startDateTime},endDateTime={endDateTime},userId={userId})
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
  "@odata.context":"https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.networkaccess.enterpriseApplicationReport)",
  "value":[
     {
        "trafficType":"private",
        "applicationId":"b12f3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d",
        "firstAccessDateTime":"2023-08-09T09:15:30Z",
        "lastAccessDateTime":"2023-08-21T16:30:45Z",
        "transactionCount":245,
        "userCount":28,
        "deviceCount":15,
        "totalBytesSent":5242880,
        "totalBytesReceived":10485760,
        "accessType":"privateAccess"
     },
     {
        "trafficType":"microsoft365",
        "applicationId":"a11e2f3c-4d5e-6f7a-8b9c-0d1e2f3a4b5c",
        "firstAccessDateTime":"2023-08-09T08:00:00Z",
        "lastAccessDateTime":"2023-08-21T18:00:00Z",
        "transactionCount":567,
        "userCount":45,
        "deviceCount":22,
        "totalBytesSent":8388608,
        "totalBytesReceived":16777216,
        "accessType":"quickAccess"
     }
  ]
}
```