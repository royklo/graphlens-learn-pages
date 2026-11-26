---
ms.date: 2025-06-30T00:00:00.0000000Z
updated_at: 2026-08-27T00:29:00.0000000Z
git_commit_id: 3457c6cd6ab08da212a962f1e21672ddfa80c14a
---

# Create fileStorageContainerTypeAppPermissionGrant - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [fileStorageContainerTypeAppPermissionGrant](resources/filestoragecontainertypeapppermissiongrant) object in a [fileStorageContainerTypeRegistration](resources/filestoragecontainertyperegistration).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainerTypeReg.Selected | FileStorageContainerTypeReg.Manage.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | FileStorageContainerTypeReg.Selected | Not available. |

Note

- When delegated tokens are used, either the SharePoint Embedded admin role or the Global admin role is required.
- If the `FileStorageContainerTypeReg.Selected` permission is used, changes are limited to [registrations](resources/filestoragecontainertyperegistration) owned by the application that makes the call.
- Created permission grants may take up to one hour to propagate.

## HTTP request

```http
PUT /storage/fileStorage/containerTypeRegistrations/{fileStorageContainerTypeRegistrationId}/applicationPermissionGrants/{appId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [fileStorageContainerTypeAppPermissionGrant](resources/filestoragecontainertypeapppermissiongrant) object. Don't include the **appId** in the body.

You can specify the following properties when you create a **fileStorageContainerTypeAppPermissionGrant**.

| Property | Type | Description |
| --- | --- | --- |
| applicationPermissions | fileStorageContainerTypeAppPermission collection | Allowed [permissions](/en-us/sharepoint/dev/embedded/development/auth#grant-container-type-application-permissions) when you use application tokens. The possible values are: `none`, `readContent`, `writeContent`, `manageContent`, `create`, `delete`, `read`, `write`, `enumeratePermissions`, `addPermissions`, `updatePermissions`, `deletePermissions`, `deleteOwnPermission`, `managePermissions`, `full`, `unknownFutureValue`. Optional. |
| delegatedPermissions | fileStorageContainerTypeAppPermission collection | Allowed [permissions](/en-us/sharepoint/dev/embedded/development/auth#grant-container-type-application-permissions) when you use delegated tokens. The possible values are: `none`, `readContent`, `writeContent`, `manageContent`, `create`, `delete`, `read`, `write`, `enumeratePermissions`, `addPermissions`, `updatePermissions`, `deletePermissions`, `deleteOwnPermission`, `managePermissions`, `full`, `unknownFutureValue`. Optional. |

## Response

If successful, this method returns a `201 Created` response code and a [fileStorageContainerTypeAppPermissionGrant](resources/filestoragecontainertypeapppermissiongrant) object in the response body.

## Examples

### Request

The following example shows how to add a new permission grant to a registration.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/storage/fileStorage/containerTypeRegistrations/33225700-9a00-4c00-84dd-0c210f203f01/applicationPermissionGrants/11335700-9a00-4c00-84dd-0c210f203f00
Content-Type: application/json

{
  "delegatedPermissions": ["readContent", "writeContent"],
  "applicationPermissions": ["full"]
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.fileStorageContainerTypeAppPermissionGrant",
  "appId": "11335700-9a00-4c00-84dd-0c210f203f00",
  "delegatedPermissions": ["readContent", "writeContent"],
  "applicationPermissions": ["full"]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestoragecontainertyperegistration-post-applicationpermissiongrants?view=graph-rest-1.0&accept=text/markdown)
