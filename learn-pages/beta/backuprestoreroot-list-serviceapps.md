---
ms.date: 2024-08-03T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List serviceApps - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [serviceApp](resources/serviceapp) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BackupRestore-Control.Read.All | BackupRestore-Control.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BackupRestore-Control.Read.All | BackupRestore-Control.ReadWrite.All |

## HTTP request

```http
GET /solutions/backupRestore/serviceApps
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [serviceApp](resources/serviceapp) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/backupRestore/serviceApps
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
  "value":
  [{
    "@odata.type": "#microsoft.graph.serviceApp",
    "id":"71633878-8321-4950-bfaf-ed285bdd1461",
    "status" : "active",
    "registrationDateTime":"2023-06-19T12:01:03.45Z",   
    "lastModifiedDateTime":"2023-06-19T12:01:03.45Z",
    "lastModifiedBy":{
        "application":{
            "id":"1fec8e78-bce4-4aaf-ab1b-5451cc387264"
        },
        "user":{
            "id":"845457dc-4bb2-4815-bef3-8628ebd1952e"
        }
    }
  },
  {
    "@odata.type": "#microsoft.graph.serviceApp",
    "id":"e9ebe5ee-bc41-4941-92d9-899ef265c27f",
    "status" : "inactive",
    "registrationDateTime":"2023-06-19T12:01:03.45Z",   
    "lastModifiedDateTime":"2023-06-19T12:01:03.45Z",
    "lastModifiedBy":{
        "application":{
            "id":"1fec8e78-bce4-4aaf-ab1b-5451cc387264"
        },
        "user":{
            "id":"845457dc-4bb2-4815-bef3-8628ebd1952e"
        }
    }
  }]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/backuprestoreroot-list-serviceapps?view=graph-rest-1.0&accept=text/markdown)
