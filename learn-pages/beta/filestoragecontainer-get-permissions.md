---
ms.date: 2026-05-19T00:00:00.0000000Z
updated_at: 2026-06-17T14:55:00.0000000Z
git_commit_id: 9381de722447f9f66269a6199419b062fa8303bb
---

# Get fileStorageContainer permission - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a specific [permission](resources/permission) from a [fileStorageContainer](resources/filestoragecontainer) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainer.Selected | FileStorageContainer.Manage.All |
| Delegated (personal Microsoft account) | FileStorageContainer.Selected | Not available. |
| Application | FileStorageContainer.Selected | Not available. |

Note

In addition to Microsoft Graph permissions, your app must have the necessary container type-level permission or permissions to call this API. For more information, see [container types](/en-us/sharepoint/dev/embedded/concepts/app-concepts/containertypes). To learn more about container type-level permissions, see [SharePoint Embedded authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth#Authorization).

## HTTP request

```http
GET /storage/fileStorage/containers/{containerId}/permissions/{permissionId}
GET /storage/fileStorage/containers/{containerId}/permissions(email='{email}')
GET /storage/fileStorage/containers/{containerId}/permissions(userPrincipalName='{userPrincipalName}')
```

Use the `{email}` or `{userPrincipalName}` alternate key only for permissions granted to a user. Use `{permissionId}` for other permission types. Alternate key values are strings and must be URL-encoded if they contain characters that aren't valid in a URL.

## Optional query parameters

This method supports the `$select` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [permission](resources/permission) object in the response body.

## Examples

### Example 1: Get a permission by ID

The following example shows how to get a permission by ID.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/storage/fileStorage/containers/b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z/permissions/cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGFkZWxldkBjb250b3NvLmNvbQ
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
  "@odata.type": "#microsoft.graph.permission",
  "id": "cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGFkZWxldkBjb250b3NvLmNvbQ",
  "roles": [
    "reader"
  ],
  "grantedToV2": {
    "user": {
      "id": "71392b2f-1765-406e-86af-5907d9bdb2ab",
      "displayName": "Adele Vance",
      "userPrincipalName": "adelev@contoso.com",
      "email": "adelev@contoso.com"
    }
  }
}
```

### Example 2: Get a permission by userPrincipalName

The following example shows how to use the **userPrincipalName** alternate key to get a permission.

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/storage/fileStorage/containers/b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z/permissions(userPrincipalName='adelev@contoso.com')
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.permission",
  "id": "cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGFkZWxldkBjb250b3NvLmNvbQ",
  "roles": [
    "reader"
  ],
  "grantedToV2": {
    "user": {
      "id": "71392b2f-1765-406e-86af-5907d9bdb2ab",
      "displayName": "Adele Vance",
      "userPrincipalName": "adelev@contoso.com",
      "email": "adelev@contoso.com"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestoragecontainer-get-permissions?view=graph-rest-1.0&accept=text/markdown)
