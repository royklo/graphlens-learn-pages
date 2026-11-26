---
ms.date: 2025-04-08T00:00:00.0000000Z
updated_at: 2026-03-25T18:45:00.0000000Z
git_commit_id: 7c59bd31ac5e2c097f080a85664a74ccc5173173
---

# reports: getDiscoveredApplicationSegmentReport - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Returns a collection of [discovered application segments](resources/networkaccess-discoveredapplicationsegmentreport) based on aggregated traffic logs for a given period.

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
GET /networkAccess/reports/getDiscoveredApplicationSegmentReport(startDateTime={startDateTime},endDateTime={endDateTime})
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| startDateTime | DateTimeOffset | Start of the period for aggregating traffic logs. Required. |
| endDateTime | DateTimeOffset | End of the period for aggregating traffic logs. Required. |
| userId | String | The Microsoft Entra ID user ID of the user in GUID format. Optional. When used, it will return only the discovered application segments accessed by the user. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [discoveredApplicationSegmentReport](resources/networkaccess-discoveredapplicationsegmentreport) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/reports/getDiscoveredApplicationSegmentReport(startDateTime=2023-01-01T00:00:00Z,endDateTime=2023-01-31T23:59:59Z,userId=null)
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability. **Note**: The acronym "API" stands for "Application Programming Interface."

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "discoveredApplicationSegmentId": "12345678-1234-1234-1234-123456789012",
      "fqdn": "app.contoso.com",
      "ip": "192.168.1.1",
      "port": 443,
      "transportProtocol": "tcp",
      "accessType": "privateAccess",
      "firstAccessDateTime": "2023-01-15T08:30:00Z",
      "lastAccessDateTime": "2023-01-20T17:45:30Z",
      "transactionCount": 250,
      "userCount": 15,
      "deviceCount": 12,
      "totalBytesSent": 2500000,
      "totalBytesReceived": 5000000
    },
    {
      "discoveredApplicationSegmentId": "98765432-9876-9876-9876-987654321098",
      "fqdn": "internal.contoso.com",
      "ip": "192.168.1.2",
      "port": 8080,
      "transportProtocol": "tcp",
      "accessType": "privateAccess",
      "firstAccessDateTime": "2023-01-10T11:20:00Z",
      "lastAccessDateTime": "2023-01-25T14:30:15Z",
      "transactionCount": 180,
      "userCount": 10,
      "deviceCount": 8,
      "totalBytesSent": 1800000,
      "totalBytesReceived": 3600000
    }
  ]
}
```