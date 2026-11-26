---
ms.date: 2025-08-22T00:00:00.0000000Z
updated_at: 2026-10-28T00:48:00.0000000Z
git_commit_id: 70e42995c9d061fcde61d34397f0a02e0d5dd234
---

# List externalPartners - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [cloudPcExternalPartner](resources/cloudpcexternalpartner) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/externalPartners
```

## Optional query parameters

This method supports the `$select` and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcExternalPartner](resources/cloudpcexternalpartner) objects in the response body.

## Examples

### Example 1: Get all external partners

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/externalPartners
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#deviceManagement/virtualEndpoint/externalPartners",
  "value": [
    {
      "id": "b3548526-e615-3785-3118-be70b3968ec5",
      "partnerId": "198d71c0-80bb-4843-8cc4-811377a49a92",
      "enableConnection": true,
      "lastSyncDateTime": "2020-11-03T12:43:14Z",
      "connectionStatus": "available",
      "statusDetails": "The external partner is available",
      "agentSetting": null
    },
    {
      "id": "635d9af4-8866-4ff4-b4ab-1bdfe17384cb",
      "partnerId": "88488ce9-b468-485a-9e2c-8fc3e477badf",
      "enableConnection": true,
      "lastSyncDateTime": "2020-11-03T12:43:14Z",
      "connectionStatus": "available",
      "statusDetails": "The external partner is available",
      "agentSetting": null
    },
    {
      "id": "987ccc45-2282-4955-b453-a6803d3eedee",
      "partnerId": "33391b76-c73e-481e-942a-dc97e887cb0b",
      "enableConnection": true,
      "lastSyncDateTime": "2020-11-03T12:43:14Z",
      "connectionStatus": "available",
      "statusDetails": "The external partner is available",
      "agentSetting": null
    },
    {
      "id": "ad0956f6-0caa-48b9-85c8-740e423b17fd",
      "partnerId": "777b7e2f-7b8f-7d3a-9a0c-07e5e87c7701",
      "enableConnection": true,
      "lastSyncDateTime": "2020-11-03T12:43:14Z",
      "connectionStatus": "available",
      "statusDetails": "The external partner is available",
      "agentSetting": {
        "agentUrl": "https://rmmExample.microsoft.com/agent/rmmExampleAgent.msi",
        "agentSha256": "EC6AF1EA0367D16DDE6639A89A080A524CEBC4D4BEDFE00ED0CAC4B865A918D8",
        "installParameters": [
            "/quiet",
            "/norestart",
            "TOKENID=e69c1577-d465-4e57-af33-0ddea43feeb1"
        ],
        "autoDeploymentEnabled": false
      }
    }
  ]
}
```

### Example 2: Use $select to get all external partners

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/externalPartners?$select=id,partnerId,enableConnection
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#deviceManagement/virtualEndpoint/externalPartners(id,partnerId,enableConnection)",
  "value": [
    {
      "id": "b3548526-e615-3785-3118-be70b3968ec5",
      "partnerId": "198d7140-80bb-4843-8cc4-811377a49a92",
      "enableConnection": true
    },
    {
      "id": "dc6422cb-3001-45a7-9dcd-21207eea6b0e",
      "partnerId": "459a0e56-da26-4ba1-a729-8eeef733425b",
      "enableConnection": true
    }
  ]
}
```