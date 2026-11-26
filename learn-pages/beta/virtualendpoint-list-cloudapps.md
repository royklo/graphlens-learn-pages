---
ms.date: 2024-08-29T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# List cloudApps - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all the [cloudPcCloudApp](resources/cloudpccloudapp) objects filtered by a provision policy ID.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | Not available. |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/cloudApps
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

If successful, this method returns a `200 OK` response code and a collection of [cloudPcCloudApp](resources/cloudpccloudapp) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudApps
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#cloudPcCloudApps",
  "value": [
    {
      "@odata.context": "https://graph.microsoft.com/beta/$metadata#cloudPcCloudApps/$entity",
      "id": "b0c2d35f-3385-46c8-a6f5-6c3dfad7708b",
      "discoveredAppId": "9a383274-a9b3-4c5f-ac95-0ea5d54fb365",
      "displayName": "Cloud App example",
      "discoveredAppName": "Paint",
      "description": "",
      "appDetail": {
        "@odata.type": "#microsoft.graph.cloudPcAutomaticDiscoveredAppDetail",
        "filePath": "C:\\Windows\\system32\\mspaint.exe",
        "commandLineArguments": "",
        "iconPath": "C:\\Windows\\system32\\mspaint.exe",
        "iconIndex": 0
      },
      "provisioningPolicyId": "jw3de35f-3385-46c8-a6f5-6c3dfad7708b",
      "appStatus": "published",
      "lastPublishedDateTime": "2022-07-15T12:19:27.7211305Z",
      "availableToUser": true,
      "addedDateTime": "2022-07-14T12:19:27.7211305Z",
      "scopeIds": ["0", "1"]
    },
    {
      "@odata.context": "https://graph.microsoft.com/beta/$metadata#cloudPcCloudApps/$entity",
      "id": "a0c2d35f-3385-46c8-a6f5-6c3dfad7708b",
      "discoveredAppId": "8a383274-a9b3-4c5f-ac95-0ea5d54fb365",
      "displayName": "Cloud App example2",
      "discoveredAppName": "Paint",
      "description": "",
      "appDetail": {
        "@odata.type": "#microsoft.graph.cloudPcAutomaticDiscoveredAppDetail",
        "filePath": "C:\\Windows\\system32\\mspaint.exe",
        "commandLineArguments": "",
        "iconPath": "C:\\Windows\\system32\\mspaint.exe",
        "iconIndex": 0
      },
      "provisioningPolicyId": "jw3de35f-3385-46c8-a6f5-6c3dfad7708b",
      "appStatus": "published",
      "lastPublishedDateTime": "2022-07-15T12:19:27.7211305Z",
      "availableToUser": true,
      "addedDateTime": "2022-07-14T12:19:27.7211305Z",
      "scopeIds": ["0", "1"]
    }
  ]
}
```