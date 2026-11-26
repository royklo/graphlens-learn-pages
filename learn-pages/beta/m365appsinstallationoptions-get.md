---
ms.date: 2024-09-19T00:00:00.0000000Z
updated_at: 2026-05-14T23:58:00.0000000Z
git_commit_id: 4edac1f62710eb01fbecbc6760ce8eb5b4dd0263
---

# Get m365AppsInstallationOptions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of an [m365AppsInstallationOptions](resources/m365appsinstallationoptions) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | OrgSettings-Microsoft365Install.Read.All | OrgSettings-Microsoft365Install.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | OrgSettings-Microsoft365Install.Read.All | OrgSettings-Microsoft365Install.ReadWrite.All |

When calling on behalf of a user, the user needs to belong to the following [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json):

- Office apps administrator (recommended)
- Global Reader

## HTTP request

```http
GET /admin/microsoft365Apps/installationOptions
```

## Optional query parameters

This method supports the `$select`[OData query parameter](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [m365AppsInstallationOptions](resources/m365appsinstallationoptions) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/microsoft365Apps/installationOptions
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#admin/microsoft365Apps/installationOptions/$entity",
    "updateChannel": "current",
    "appsForWindows": {
        "isMicrosoft365AppsEnabled": true,
        "isProjectEnabled": true,
        "isSkypeForBusinessEnabled": false,
        "isVisioEnabled": false
    },
    "appsForMac": {
        "isMicrosoft365AppsEnabled": false,
        "isSkypeForBusinessEnabled": true
    }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/m365appsinstallationoptions-get?view=graph-rest-1.0&accept=text/markdown)
