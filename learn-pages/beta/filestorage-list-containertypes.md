---
ms.date: 2025-06-30T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List containerTypes - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [fileStorageContainerType](resources/filestoragecontainertype) objects and their properties for the current tenant.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainerType.Manage.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

> 
> **Note:** Either the SharePoint Embedded admin role or the Global admin role is required to call this API.

## HTTP request

```http
GET /storage/fileStorage/containerTypes
```

## Optional query parameters

This method supports the `$filter`, `$select`, `$orderby`, `$count`, `$top`, and `$skip` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [fileStorageContainerType](resources/filestoragecontainertype) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/storage/fileStorage/containerTypes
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
      "@odata.type": "#microsoft.graph.fileStorageContainerType",
      "id": "de988700-d700-020e-0a00-0831f3042f00",
      "name": "Container Type 1",
      "owningAppId": "11335700-9a00-4c00-84dd-0c210f203f00",
      "billingClassification": "trial",
      "createdDateTime": "01/20/2025",
      "expirationDateTime": "02/20/2025",
      "etag": "RVRhZw==",
      "settings": {
        "urlTemplate": "https://app.contoso.com/redirect?tenant={tenant-id}&drive={drive-id}&folder={folder-id}&item={item-id}",
        "isDiscoverabilityEnabled": true,
        "isSearchEnabled": true,
        "isItemVersioningEnabled": true,
        "itemMajorVersionLimit": 50,
        "maxStoragePerContainerInBytes": 104857600,
        "isSharingRestricted": false,
        "consumingTenantOverridables": "",
        "agent": {
          "chatEmbedAllowedHosts": ["https://contoso.com", "https://localhost:5000"]
        }
      }
    },
    {
      "@odata.type": "#microsoft.graph.fileStorageContainerType",
      "id": "88aeae-d700-020e-0a00-0831f3042f01",
      "name": "Container Type 2",
      "owningAppId": "33225700-9a00-4c00-84dd-0c210f203f01",
      "billingClassification": "standard",
      "createdDateTime": "01/20/2025",
      "expirationDateTime": null,
      "etag": "RVRhZw==",
      "settings": {
        "urlTemplate": "",
        "isDiscoverabilityEnabled": true,
        "isSearchEnabled": true,
        "isItemVersioningEnabled": false,
        "itemMajorVersionLimit": 100,
        "maxStoragePerContainerInBytes": 104857600,
        "isSharingRestricted": false,
        "consumingTenantOverridables": ""
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestorage-list-containertypes?view=graph-rest-1.0&accept=text/markdown)
