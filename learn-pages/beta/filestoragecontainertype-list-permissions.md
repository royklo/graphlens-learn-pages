---
ms.date: 2026-02-27T00:00:00.0000000Z
updated_at: 2026-04-15T04:41:00.0000000Z
git_commit_id: 6aa6205757d4f15507375c60f4a442f6a2381b9a
---

# List permissions for a fileStorageContainerType - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the list of [permission](resources/permission) objects associated with a [fileStorageContainerType](resources/filestoragecontainertype). Each permission represents a user with management rights to the container type.

The calling user must be listed in the **permissions** collection for the container type with the `owner` role, or be a SharePoint Embedded Administrator or Global Administrator.

Note

- Guest users can't perform this operation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainerType.Manage.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /storage/fileStorage/containerTypes/{fileStorageContainerTypeId}/permissions
```

## Optional query parameters

This method supports the `$count`, `$filter`, `$orderby`, `$select`, and `$top` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [permission](resources/permission) objects in the response body.

## Examples

### Request

The following example shows a request to list all permissions for a container type.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/storage/fileStorage/containerTypes/de988700-d700-020e-0a00-0831f3042f00/permissions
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
      "@odata.type": "#microsoft.graph.permission",
      "id": "b3duZXJfODc2NTQzMjEtNDMyMS00MzIxLTQzMjEtMjEwOTg3NjU0MzIx",
      "roles": ["owner"],
      "grantedToV2": {
        "user": {
          "id": "87654321-4321-4321-4321-210987654321"
        }
      }
    },
    {
      "@odata.type": "#microsoft.graph.permission",
      "id": "b3duZXJfMTExMTExMTEtMTExMS0xMTExLTExMTEtMTExMTExMTExMTEx",
      "roles": ["owner"],
      "grantedToV2": {
        "user": {
          "id": "11111111-1111-1111-1111-111111111111"
        }
      }
    }
  ]
}
```