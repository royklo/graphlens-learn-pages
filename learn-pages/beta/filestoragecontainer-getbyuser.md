---
ms.date: 2026-07-01T00:00:00.0000000Z
updated_at: 2026-09-15T04:58:00.0000000Z
git_commit_id: cb1247e8f343bcf7a3124d34559764f517c85184
---

# fileStorageContainer: getByUser - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [fileStorageContainer](resources/filestoragecontainer) objects that are owned by a user (either as `owner` or as `principalOwner`). You can also filter the results to only list containers for which the user is the `principalOwner`.

Important

- Only supported for delegated admin requests. Requests made without a user context (app-only authentication) or in a non-admin context aren't currently supported.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | FileStorageContainer.Manage.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /storage/fileStorage/containers/getByUser(userPrincipalName='{userPrincipalName}')
GET /storage/fileStorage/containers/getByUser(userPrincipalName='{userPrincipalName}', role='{role}')
GET /storage/fileStorage/containers/getByUser(userObjectId={userObjectId})
GET /storage/fileStorage/containers/getByUser(userObjectId={userObjectId}, role='{role}')
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| `userPrincipalName` | String | The user principal name of the user whose containers are being fetched. Required when `userObjectId` isn't specified. |
| `userObjectId` | Guid | The Microsoft Entra user object ID of the user whose containers are being fetched. Required when `userPrincipalName` isn't specified. |
| `role` | String | The user's role in the container. Allowed values are `owner` and `principalOwner`. Optional. |

**NOTE:** You must provide either `userPrincipalName` or `userObjectId`.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [fileStorageContainer](resources/filestoragecontainer) collection in the response body.

## Examples

### Example 1: Get fileStorageContainers by User Principal Name

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/storage/fileStorage/containers/getByUser(userPrincipalName='user@contoso.onmicrosoft.com', role='owner')
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#storage/fileStorage/containers",
  "@odata.count": 1,
  "value": [
    {
      "@odata.type": "#microsoft.graph.fileStorageContainer",
      "id": "b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z",
      "displayName": "My File Storage Container",
      "containerTypeId": "e2756c4d-fa33-4452-9c36-2325686e1082",
      "createdDateTime": "2021-11-24T15:41:52.347Z",
      "ownershipType": "userOwned",
      "settings": {
        "isOcrEnabled": false
      }
    }
  ]
}
```

### Example 2: Get fileStorageContainers by User Object ID

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/storage/fileStorage/containers/getByUser(userObjectId=12345678-1234-1234-1234-123456789012, role='principalOwner')
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#storage/fileStorage/containers",
  "@odata.count": 1,
  "value": [
    {
      "@odata.type": "#microsoft.graph.fileStorageContainer",
      "id": "b!ISJs1WRro0y0EWgkUYcktDa0mE8zSlFEqFzqRn70Zwp1CEtDEBZgQICPkRbil_5Z",
      "displayName": "My File Storage Container",
      "containerTypeId": "e2756c4d-fa33-4452-9c36-2325686e1082",
      "createdDateTime": "2021-11-24T15:41:52.347Z",
      "ownershipType": "userOwned",
      "settings": {
        "isOcrEnabled": false
      }
    }
  ]
}
```