---
ms.date: 2025-07-06T00:00:00.0000000Z
updated_at: 2025-08-06T00:47:00.0000000Z
git_commit_id: 6239a11941896f414aa4d0b8719b562229b6fdc7
---

# List customAppScopes (UnifiedRbacApplicationMultiple) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [customAppScope](resources/customappscope) objects for an RBAC provider.

Only the Microsoft Defender XDR Unified RBAC provider is supported.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RoleManagement.Read.Defender | RoleManagement.Read.All, RoleManagement.ReadWrite.Defender |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | RoleManagement.Read.Defender | RoleManagement.Read.All, RoleManagement.ReadWrite.Defender |

## HTTP request

For a Defender provider:

```http
GET /roleManagement/defender/customAppScopes
```

## Optional query parameters

This method supports the `$filter` and `$count`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. Note that `$filter` doesn't work for nested properties stored in the **customAttributes** property.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [customAppScope](resources/customappscope) objects in the response body.

## Examples

### Request

The following example shows how to request all **customAppScope** objects of Unified Rbac Defender provider.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/roleManagement/defender/customAppScopes
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#roleManagement/defender/customAppScopes",
    "value": [
        {
        "id": "00567",
        "type": "DeviceGroups",
        "displayName": "TLV1",
        "description": "TLV floor 1 devices",
        "customAttributes" : []
    },
    {
        "id": "00123",
        "type": "UserGroupIds",
        "displayName": "NHS.local",
        "description": "Rambam 5th floor",
        "customAttributes" : [ ]
    }
    ]
}
```