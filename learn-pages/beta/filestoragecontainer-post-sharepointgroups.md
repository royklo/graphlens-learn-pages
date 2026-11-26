---
ms.date: 2025-01-31T00:00:00.0000000Z
updated_at: 2026-05-01T04:08:00.0000000Z
git_commit_id: 4ab08a3d3e60e7d26d9038233d570333485c4f61
---

# Create sharePointGroup - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [sharePointGroup](resources/sharepointgroup) object. The **sharePointGroup** only exists within the scope of the [fileStorageContainer](resources/filestoragecontainer) in which it was created. To add permissions for the **sharePointGroup** on [driveItem](resources/driveitem) objects, you must use the [Create permission on a driveItem](driveitem-post-permissions) API. Up to 10,000 **sharePointGroup** objects can be created per **fileStorageContainer**. For more information on service limits, see [SharePoint online limits](/en-us/office365/servicedescriptions/sharepoint-online-service-description/sharepoint-online-limits#sharepoint-groups).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | FileStorageContainer.Selected | Not available. |

Note

In addition to Microsoft Graph permissions, applications calling this API must at least have the `AddPermissions` container type-level permission on the container type of the corresponding containers. For more information, see [container types](/en-us/sharepoint/dev/embedded/concepts/app-concepts/containertypes). To learn more about container type-level permissions, see [SharePoint Embedded authorization](/en-us/sharepoint/dev/embedded/concepts/app-concepts/auth#authorization).

## HTTP request

```http
POST /storage/fileStorage/containers/{fileStorageContainerId}/sharePointGroups
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [sharePointGroup](resources/sharepointgroup) object.

You can specify the following properties when you create a **sharePointGroup**.

| Property | Type | Description |
| --- | --- | --- |
| description | String | A user-visible description of the **sharePointGroup**. The description can't be longer than 512 characters. Optional. |
| title | String | The title of the **sharePointGroup**. The title can't be longer than 255 characters. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [sharePointGroup](resources/sharepointgroup) object in the response body.

## Examples

### Request

The following example shows a request that creates a new **sharePointGroup** that is local to a **fileStoragContainer**. The title and description of the **sharePointGroup** are shown in the request body.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/storage/fileStorage/containers/b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z/sharePointGroups
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.sharePointGroup",
  "title": "Sample Group",
  "description": "This is a sample description"
}
```

---

### Response

The following example shows the response. The group is successfully created with a newly assigned ID that acts as an identifier.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.sharePointGroup",
  "id" : "ZGYwZTEzYTgtOTExOS00MjdmLWEzNjktOTdjOWM3YjNlYjcyXzE0",
  "title": "Sample Group",
  "description": "This is sample description",
  "principalId": "4"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/filestoragecontainer-post-sharepointgroups?view=graph-rest-1.0&accept=text/markdown)
