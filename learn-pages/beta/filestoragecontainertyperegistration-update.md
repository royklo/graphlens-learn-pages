---
ms.date: 2025-06-30T00:00:00.0000000Z
updated_at: 2026-08-27T00:29:00.0000000Z
git_commit_id: 3457c6cd6ab08da212a962f1e21672ddfa80c14a
---

# Update fileStorageContainerTypeRegistration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [fileStorageContainerTypeRegistration](resources/filestoragecontainertyperegistration) object.

Note

- [The settings in the fileStorageContainerType](resources/filestoragecontainertypesettings) control which [settings](resources/filestoragecontainertyperegistrationsettings) can be updated.
- The updated settings change the behavior of new **fileStorageContainer** objects, but existing containers might require their [settings](resources/filestoragecontainer) to be updated directly. Some settings can't be updated at all, for example, changing the storage capability.
- Agent-related settings have additional restrictions when overriding them in a consuming tenant. An override for `agent.chatEmbedAllowedHosts` must be a subset of the value defined in the [owning container type](resources/filestoragecontainertype). For example, if the owning container type sets `agent.chatEmbedAllowedHosts` to `["https://contoso.com", "https://localhost:5000"]`, an override can be either `["https://contoso.com"]`, `["https://localhost:5000"]`, or even `[]`. However, the setting cannot be overridden to `["https://fabrikam.com"]`. Learn more about [SharePoint Embedded agent](/en-us/sharepoint/dev/embedded/development/declarative-agent/spe-da-adv)
- Updated settings and permission grants may take up to one hour to propagate.

ETag is used for optimistic concurrency control. It must match the value from [Create](filestorage-post-containertyperegistrations), [Get](filestoragecontainertyperegistration-get) or the previous Update.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainerTypeReg.Selected | FileStorageContainerTypeReg.Manage.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | FileStorageContainerTypeReg.Selected | Not available. |

Note

- When delegated tokens are used, either the SharePoint Embedded admin role or the Global admin role is required.
- If the `FileStorageContainerTypeReg.Selected` permission is used, changes are limited to [registrations](resources/filestoragecontainertyperegistration) owned by the application that makes the call.

## HTTP request

```http
PATCH /storage/fileStorage/containerTypeRegistrations/{fileStorageContainerTypeRegistrationId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| settings | [fileStorageContainerTypeRegistrationSettings](resources/filestoragecontainertyperegistrationsettings) | fileStorageContainerTypeRegistration settings. The subset that can be updated depends on the overridable settings in the [fileStorageContainerTypeSettings](resources/filestoragecontainertypesettings). Optional. |
| applicationPermissionGrants | [fileStorageContainerTypeAppPermissionGrant](resources/filestoragecontainertypeapppermissiongrant) collection | define the access privileges of applications on containers of a specific fileStorageContainerType. Optional. |
| etag | String | Used for optimistic concurrency control. Must match the value returned from a [Create](filestorage-post-containertyperegistrations) or [Get](filestoragecontainertyperegistration-get) request. Required. |

## Response

If successful, this method returns a `200 OK` response code and an updated [fileStorageContainerTypeRegistration](resources/filestoragecontainertyperegistration) object in the response body.

## Examples

### Example 1: Update a fileStorageContainerTypeRegistration setting

The following example shows how to update a **fileStorageContainerTypeRegistration** where the owning **fileStorageContainerType** marked **isSearchEnabled** as an overridable setting. The **sharingCapability** property can always be overridden.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/storage/fileStorage/containerTypeRegistrations/de988700-d700-020e-0a00-0831f3042f00
Content-Type: application/json

{
  "settings": {
    "sharingCapability": "externalUserAndGuestSharing",
    "isSearchEnabled": false
  },
  "applicationPermissionGrants": [
    {
      "appId": "33225700-9a00-4c00-84dd-0c210f203f01",
      "delegatedPermissions": ["full"],
      "applicationPermissions": ["none"]
    }
  ],
  "etag": "RVRhZw=="
}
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
  "@odata.type": "#microsoft.graph.fileStorageContainerTypeRegistration",
  "id": "de988700-d700-020e-0a00-0831f3042f00",
  "name": "Container Type Name",
  "owningAppId": "11335700-9a00-4c00-84dd-0c210f203f00",
  "billingClassification": "trial",
  "billingStatus": "valid",
  "registredDateTime": "01/20/2025",
  "expirationDateTime": "02/20/2025",
  "etag": "RVRhZyArIDE=",
  "settings": {
    "sharingCapability": "externalUserAndGuestSharing",
    "urlTemplate": "https://app.contoso.com/redirect?tenant={tenant-id}&drive={drive-id}&folder={folder-id}&item={item-id}",
    "isDiscoverabilityEnabled": true,
    "isSearchEnabled": false,
    "isItemVersioningEnabled": true,
    "itemMajorVersionLimit": 50,
    "maxStoragePerContainerInBytes": 104857600,
    "isSharingRestricted": false
  },
  "applicationPermissionGrants": [
    {
      "appId": "33225700-9a00-4c00-84dd-0c210f203f01",
      "delegatedPermissions": ["full"],
      "applicationPermissions": ["none"]
    }
  ]
}
```

### Example 2: Update a fileStorageContainerTypeRegistration without ETag

The following example shows how to update a **fileStorageContainerTypeRegistration** without an **etag** that results in a `400 Bad Request`.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/storage/fileStorage/containerTypeRegistrations/de988700-d700-020e-0a00-0831f3042f00
Content-Type: application/json

{
  "settings": {
    "sharingCapability": "externalUserAndGuestSharing"
  },
  "applicationPermissionGrants": [
    {
      "appId": "33225700-9a00-4c00-84dd-0c210f203f01",
      "delegatedPermissions": ["full"],
      "applicationPermissions": ["none"]
    }
  ]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
```

### Example 3: Update a non-overridable fileStorageContainerTypeRegistration setting

The following example shows how to update a **fileStorageContainerTypeRegistration** setting that isn't overridable in the **fileStorageContainerType**. In this example, the **urlTemplate** property isn't overridable.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/storage/fileStorage/containerTypeRegistrations/de988700-d700-020e-0a00-0831f3042f00
Content-Type: application/json

{
  "settings": {
    "urlTemplate": "https://fabrikam.example.com/{0}"
  },
  "applicationPermissionGrants": [
    {
      "appId": "33225700-9a00-4c00-84dd-0c210f203f01",
      "delegatedPermissions": ["full"],
      "applicationPermissions": ["none"]
    }
  ]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestoragecontainertyperegistration-update?view=graph-rest-1.0&accept=text/markdown)
