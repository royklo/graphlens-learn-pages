---
ms.date: 2026-05-19T00:00:00.0000000Z
updated_at: 2026-06-17T14:55:00.0000000Z
git_commit_id: 9381de722447f9f66269a6199419b062fa8303bb
---

# Update fileStorageContainer permission - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update an existing [permission](resources/permission) on a [fileStorageContainer](resources/filestoragecontainer) by making a PATCH request on the permission resource. Only the **roles** property can be updated. One role per user is supported.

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
PATCH /storage/fileStorage/containers/{containerId}/permissions/{permissionId}
PATCH /storage/fileStorage/containers/{containerId}/permissions(email='{email}')
PATCH /storage/fileStorage/containers/{containerId}/permissions(userPrincipalName='{userPrincipalName}')
```

Use the `{email}` or `{userPrincipalName}` alternate key only for permissions granted to a user. Use `{permissionId}` for other permission types. Alternate key values are strings and must be URL-encoded if they contain characters that aren't valid in a URL.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply the new value for the **roles** property.

| Permission type | Property | Type | Description |
| --- | --- | --- | --- |
| User | roles | Collection of String | Supported roles are `reader`, `writer`, `manager`, and `owner`. Required. |

## Response

If successful, this method returns a `200 OK` response code and an updated [permission](resources/permission) object in the response body.

## Examples

### Example 1: Update a permission by ID

The following example shows how to update a permission by ID.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/storage/fileStorage/containers/b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z/permissions/cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGpobmFAY29udG9zby5jb20
Content-Type: application/json

{
  "roles": ["manager"]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.permission",
  "id": "cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGpobmFAY29udG9zby5jb20",
  "roles": [
    "manager"
  ],
  "grantedToV2": {
    "user": {
      "id": "71392b2f-1765-406e-86af-5907d9bdb2ab",
      "displayName": "Jacob Hancock",
      "userPrincipalName": "jhan@contoso.com",
      "email": "jhan@contoso.com"
    }
  }
}
```

### Example 2: Update a permission by userPrincipalName

The following example shows how to use the **userPrincipalName** alternate key to update a permission.

#### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/storage/fileStorage/containers/b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z/permissions(userPrincipalName='jhan@contoso.com')
Content-Type: application/json

{
  "roles": ["manager"]
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.permission",
  "id": "cmVhZGVyX2k6MCMuZnxtZW1iZXJzaGlwfGpobmFAY29udG9zby5jb20",
  "roles": [
    "manager"
  ],
  "grantedToV2": {
    "user": {
      "id": "71392b2f-1765-406e-86af-5907d9bdb2ab",
      "displayName": "Jacob Hancock",
      "userPrincipalName": "jhan@contoso.com",
      "email": "jhan@contoso.com"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestoragecontainer-update-permissions?view=graph-rest-1.0&accept=text/markdown)
