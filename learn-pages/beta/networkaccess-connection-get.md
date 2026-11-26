---
ms.date: 2025-04-20T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# Get connection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of a [connection](resources/networkaccess-connection) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess-Reports.Read.All | NetworkAccess.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess-Reports.Read.All | NetworkAccess.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/logs/connections/{connectionId}
```

## Optional query parameters

This method supports the `$select` OData query parameters [OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.networkaccess.connection](resources/networkaccess-connection) object in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/logs/connections/6e3f9793-04a3-9473-f647-29adc069debb
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": {
    "@odata.type": "#microsoft.graph.networkaccess.connection",
    "id": "6e3f9793-04a3-9473-f647-29adc069debb",
    "createdDateTime": "2025-04-20T10:00:00Z",
    "tenantId": "contoso.onmicrosoft.com",
    "lastUpdateDateTime": "2025-04-20T10:15:00Z",
    "endDateTime": "2025-04-20T10:30:00Z",
    "status": "closed",
    "trafficType": "internet",
    "transactionCount": 15,
    "transactionBlockCount": 2,
    "sentBytes": 25600,
    "receivedBytes": 51200,
    "destinationIp": "13.107.6.152",
    "destinationPort": 443,
    "destinationFqdn": "graph.microsoft.com",
    "userId": "87d349ed-44d7-43e1-9a83-5f2406dee5bd",
    "sourceIp": "192.168.1.100",
    "sourcePort": 54321,
    "initiatingProcessName": "msedge.exe",
    "deviceId": "5b7c0300-45c3-487c-a6d3-a3098cb6e51b",
    "deviceOperatingSystem": "Windows",
    "deviceOperatingSystemVersion": "10.0.19045",
    "agentVersion": "1.0.2307.15",
    "applicationSnapshot": {
      "@odata.type": "microsoft.graph.networkaccess.applicationSnapshot",
      "appId": "00000003-0000-0000-c000-000000000000"
    },
    "privateAccessDetails": {
      "@odata.type": "microsoft.graph.networkaccess.privateAccessDetails",
      "connectorId": "e1a83a2c-5689-4f1c-b8ba-698606c784c9",
      "connectorName": "connector-1",
      "connectorIp": "10.0.0.100",
      "connectionStatus": "closed",
      "accessType": "privateAccess",
      "processingRegion": "westus2"
    },
    "deviceCategory": "client",
    "userPrincipalName": "johndoe@contoso.com",
    "transportProtocol": "tcp",
    "networkProtocol": "ipv4",
    "popProcessingRegion": "westus2",
    "homeTenantId": "253ba0e4-b4b0-4755-8cd8-0f5267fade6a",
    "crossTenantAccessType": "b2bCollaboration",
    "deviceJoinType": "microsoftEntraJoined"
  }
}
```