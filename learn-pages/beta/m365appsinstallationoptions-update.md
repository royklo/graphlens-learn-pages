---
ms.date: 2024-09-19T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update m365AppsInstallationOptions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [m365AppsInstallationOptions](resources/m365appsinstallationoptions) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | OrgSettings-Microsoft365Install.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | OrgSettings-Microsoft365Install.ReadWrite.All | Not available. |

When calling on behalf of a user, the user needs to belong to the Office apps administrator role.

## HTTP request

```http
PATCH /admin/microsoft365Apps/installationOptions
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
| updateChannel | [appsUpdateChannelType](resources/m365appsinstallationoptions#appsupdatechanneltype-values) | Specifies how often users get feature updates for Microsoft 365 apps installed on devices running Windows. The possible values are: `current`, `monthlyEnterprise`, or `semiAnnual`, with corresponding update frequencies of `As soon as they're ready`, `Once a month`, and `Every six months`. Include the `Prefer: include-unknown-enum-members` header to explicitly request for enum values beyond `unknownFutureValue`. |
| appsForWindows | [appsInstallationOptionsForWindows](resources/appsinstallationoptionsforwindows) | The Microsoft 365 apps installation options container object for a Windows platform. |
| appsForMac | [appsInstallationOptionsForMac](resources/appsinstallationoptionsformac) | The Microsoft 365 apps installation options container object for a MAC platform. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Set the Microsoft 365 update channel

#### Request

The following examples show a requet to set the Microsoft 365 update channel.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/admin/microsoft365Apps/installationOptions
Content-Type: application/json

{
  "updateChannel": "current"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content

```

### Example 2: Set the Microsoft 365 apps installation options

#### Request

The following example shows a request to set the Microsoft 365 apps installation options for a platform.

```http
PATCH https://graph.microsoft.com/beta/admin/microsoft365Apps/installationOptions
Content-Type: application/json

{
  "appsForWindows": {
    "isMicrosoft365AppsEnabled": true,
    "isVisioEnabled": false
  }
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content

```

### Example 3: Update channel and installation options

#### Request

The following example shows a request to set Microsoft 365 apps update channel and installation options simutaneously.

```http
PATCH https://graph.microsoft.com/beta/admin/microsoft365Apps/installationOptions
Content-Type: application/json

{
  "updateChannel": "monthlyEnterprise",
  "appsForWindows": {
    "isMicrosoft365AppsEnabled": true,
    "isProjectEnabled": false,
    "isSkypeForBusinessEnabled": true,
    "isVisioEnabled": false
  },
  "appsForMac": {
    "isMicrosoft365AppsEnabled": true,
    "isSkypeForBusinessEnabled": false
  }
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content

```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/m365appsinstallationoptions-update?view=graph-rest-1.0&accept=text/markdown)
