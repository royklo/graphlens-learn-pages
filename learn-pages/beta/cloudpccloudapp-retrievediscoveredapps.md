---
ms.date: 2025-06-12T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# cloudPcCloudApp: retrieveDiscoveredApps - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [cloudPcDiscoveredApp](resources/cloudpcdiscoveredapp) objects whose [appdetails](resources/cloudpccloudappdetail) can be used to map to a [cloudPcCloudApp](resources/cloudpccloudapp) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/cloudApps/retrieveDiscoveredApps(sourceId={sourceId},provisioningPolicyId=@provisioningPolicyId)
```

## Query parameters

In the request URL, provide the following required query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| provisioningPolicyId | String | The GUID of the provisioning policy ID. |
| sourceId | String | The GUID of the source ID that represents the image ID. |

This operation doesn't support the [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcDiscoveredApp](resources/cloudpcdiscoveredapp) objects in the response body.

## Examples

### Request

The following example shows the request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudApps/retrieveDiscoveredApps(sourceId='30d0e128-de93-41dc-89ec-33d84bb662a0',provisionPolicyId='30d0e128-de93-41dc-89ec-33d84bb662a0')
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.cloudPcDiscoveredApp)",
  "value": [
    {
      "discoveredAppId": "9a383274-a9b3-4c5f-ac95-0ea5d54fb365",
      "appName": "Character Map",
      "appDetail": {
        "filePath": "C:\\Windows\\system32\\charmap.exe",
        "commandLineArguments": "",
        "iconPath": "C:\\Windows\\system32\\charmap.exe",
        "iconIndex": 0
      }
    },
    {
      "discoveredAppId": "ja383274-a9b3-4c5f-ac95-0ea5d54fb365",
      "appName": "Paint",
      "appDetail": {
        "filePath": "C:\\Windows\\system32\\mspaint.exe",
        "commandLineArguments": "",
        "iconPath": "C:\\Windows\\system32\\mspaint.exe",
        "iconIndex": 0
      }
    }
  ]
}
```