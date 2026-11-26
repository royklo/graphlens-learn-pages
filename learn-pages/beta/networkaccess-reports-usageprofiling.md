---
ms.date: 2025-04-08T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# reports: usageProfiling - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Returns an object containing [count tables for the traffic types](resources/networkaccess-usageprofilingpoint) in Global Secure Access, aggregated by the time period specified.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess.Read.All | NetworkAccess.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.Read.All | NetworkAccess.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/reports/usageProfiling(startDateTime={startDateTime},endDateTime={endDateTime},aggregatedBy={aggregatedBy})
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| startDateTime | DateTimeOffset | Start of the period for aggregating traffic logs. Required. |
| endDateTime | DateTimeOffset | End of the period for aggregating traffic logs. Required. |
| aggregatedBy | microsoft.graph.networkaccess.aggregationFilter | The aggregation type for the returned data. Options include: `transactions`, `users`, `devices`, `bytesSent`, `bytesReceived`, `totalBytes`, `connections`. Required. |
| discoveredApplicationSegmentId | String | The unique identifier of the discovered application segment. Optional. |
| applicationId | String | The unique identifier of the application for which the traffic data is being queried. Optional. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [usageProfilingPoint](resources/networkaccess-usageprofilingpoint) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/reports/usageProfiling(startDateTime=2023-03-01T00:00:00Z,endDateTime=2023-03-31T23:59:59Z,aggregatedBy='transactions',discoveredApplicationSegmentId=null)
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
  "value": [
    {
      "timeStampDateTime": "2023-03-01T00:00:00Z",
      "totalTrafficCount": 5280,
      "microsoft365AccessTrafficCount": 2150,
      "privateAccessTrafficCount": 1430,
      "internetAccessTrafficCount": 1400,
      "microsoftAccessTrafficCount": 300
    },
    {
      "timeStampDateTime": "2023-03-02T00:00:00Z",
      "totalTrafficCount": 4950,
      "microsoft365AccessTrafficCount": 2000,
      "privateAccessTrafficCount": 1350,
      "internetAccessTrafficCount": 1300,
      "microsoftAccessTrafficCount": 300
    },
    {
      "timeStampDateTime": "2023-03-03T00:00:00Z",
      "totalTrafficCount": 3800,
      "microsoft365AccessTrafficCount": 1600,
      "privateAccessTrafficCount": 1000,
      "internetAccessTrafficCount": 950,
      "microsoftAccessTrafficCount": 250
    }
  ]
}
```