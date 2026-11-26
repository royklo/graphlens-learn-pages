---
ms.date: 2024-08-19T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 52fb07ddd31235d674ba39d3edd2a2dd0f4dde8c
---

# List galleryImages - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the properties and relationships of the [cloudPcGalleryImage](resources/cloudpcgalleryimage) objects.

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
GET /deviceManagement/virtualEndpoint/galleryImages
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

If successful, this method returns a `200 OK` response code and a collection of [cloudPcGalleryImage](resources/cloudpcgalleryimage) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/galleryImages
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#deviceManagement/virtualEndpoint/galleryImages",
  "value": [
    {
      "id": "microsoftwindowsdesktop_windows-ent-cpc_win11-23h2-ent-cpc",
      "displayName": "Windows 11 Enterprise 23H2",
      "offerDisplayName": "Windows 11 Enterprise",
      "skuDisplayName": "23H2",
      "publisher": "microsoftwindowsdesktop",
      "publisherName": "microsoftwindowsdesktop",
      "offer": "windows-ent-cpc",
      "offerName": "windows-ent-cpc",
      "sku": "win11-23h2-ent-cpc",
      "skuName": "win11-23h2-ent-cpc",
      "recommendedSku": "light",
      "status": "supported",
      "sizeInGB": 64,
      "startDate": "2023-10-31",
      "endDate": "2026-11-10",
      "expirationDate": "2027-05-10",
      "osVersionNumber": "10.0.22631.0"
    },
    {
      "id": "microsoftwindowsdesktop_windows-ent-cpc_win11-24H2-ent-cpc",
      "displayName": "Windows 11 Enterprise 24H2",
      "offerDisplayName": "Windows 11 Enterprise",
      "skuDisplayName": "24H2",
      "publisher": "microsoftwindowsdesktop",
      "publisherName": "microsoftwindowsdesktop",
      "offer": "windows-ent-cpc",
      "offerName": "windows-ent-cpc",
      "sku": "win11-24H2-ent-cpc",
      "skuName": "win11-24H2-ent-cpc",
      "recommendedSku": "light",
      "status": "supported",
      "sizeInGB": 64,
      "startDate": "2024-09-30",
      "endDate": "2027-10-11",
      "expirationDate": "2028-04-11",
      "osVersionNumber": "10.0.26100.0"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-list-galleryimages?view=graph-rest-1.0&accept=text/markdown)
