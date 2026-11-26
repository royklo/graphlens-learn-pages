---
ms.date: 2025-04-08T00:00:00.0000000Z
updated_at: 2025-12-02T00:35:00.0000000Z
git_commit_id: 9cf0c66b58e879e19cc0d99684b531922ad35808
---

# List remoteNetworkHealthEvent objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [remoteNetworkHealthEvent](resources/networkaccess-remotenetworkhealthevent) objects and their properties.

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

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/logs/remoteNetworks
```

## Optional query parameters

This method supports the following OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

| Name | Syntax | Notes |
| --- | --- | --- |
| Server-side pagination | @odata.nextLink=https://graph.microsoft.com/beta/networkAccess/logs/remoteNetworks?$skiptoken="generatedtoken" | The page size defaults to and is limited to 1000. |
| Filter | /logs/remoteNetworks?$filter=status eq 'bgpConnected' | All properties are filterable. |
| Sort | /logs/remoteNetworks?$orderby=createdDateTime desc | You can order by all properties. |
| Top | /logs/remoteNetworks?$top=50 | The maximum value is 1000. |
| Select | /logs/remoteNetworks?$select=id,remoteNetworkId,status | Select specific properties. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [remoteNetworkHealthEvent](resources/networkaccess-remotenetworkhealthevent) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/logs/remoteNetworks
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
  "@odata.context": "https://graph.microsoft.com/beta/networkAccess/logs/$metadata#remoteNetworks",
  "@odata.nextLink": "https://graph.microsoft.com/beta/networkAccess/logs/remoteNetworks?$skiptoken=164190b1473351bb7d1dbebf20c81cfc3844e5d55b80e32b8d73b99cf523f5a0",
  "value": [
    {
      "@odata.type": "#microsoft.graph.networkaccess.remoteNetworkHealthEvent",
      "id": "9f1946c1-229b-aaed-3034-3d7d1da819db",
      "remoteNetworkId": "ef147e40-db4c-40e4-9e63-f254f576421f",
      "createdDateTime": "2023-03-15T10:23:45Z",
      "sourceIp": "192.168.1.1",
      "destinationIp": "10.0.0.1",
      "description": "BGP connection established",
      "bgpRoutesAdvertisedCount": 15,
      "status": "bgpConnected",
      "sentBytes": 15420,
      "receivedBytes": 8670
    },
    {
      "@odata.type": "#microsoft.graph.networkaccess.remoteNetworkHealthEvent",
      "id": "7c3d5a82-1f4b-9e7d-2045-2c8e2ab93e51",
      "remoteNetworkId": "ef147e40-db4c-40e4-9e63-f254f576421f",
      "createdDateTime": "2023-03-14T08:15:30Z",
      "sourceIp": "192.168.1.1",
      "destinationIp": "10.0.0.1",
      "description": "Tunnel connection established",
      "bgpRoutesAdvertisedCount": 12,
      "status": "tunnelConnected",
      "sentBytes": 12580,
      "receivedBytes": 7350
    }
  ]
}

```