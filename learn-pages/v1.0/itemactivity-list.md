---
ms.date: 2026-03-31T00:00:00.0000000Z
updated_at: 2026-04-22T00:40:00.0000000Z
git_commit_id: 816738a74741902680bb3cc1525655ec8149d2b6
---

# List activities - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

List the recent [activities](resources/itemactivity) that took place on a [drive](resources/drive), [list](resources/list), item, or within an item hierarchy.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Files.Read | Files.Read.All, Files.ReadWrite, Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Files.Read.All | Files.ReadWrite.All, Sites.Read.All, Sites.ReadWrite.All |

## HTTP request

```http
GET /drives/{drive-id}/activities
GET /drives/{drive-id}/items/{item-id}/activities
GET /sites/{site-id}/lists/{list-id}/activities
GET /sites/{site-id}/lists/{list-id}/items/{item-id}/activities
```

## Optional query parameters

This method doesn't support [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [itemActivity](resources/itemactivity) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/drives/b!kjtJnMGCeEeNkZsY18PtOiNjCV0Z9s9Fqyly8jKvPEB2kal9T5pOT5y7TXClirlE/items/01BYE5RZZ3CIHERNM6RZELODVGWI5T4B76/activities
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "value": [
        {
            "id": "EJalEvjV1EgIYFQAAAAAAA==",
            "access": {},
            "activityDateTime": "2017-07-29T18:34:40Z",
            "actor": {
                "user": {
                    "displayName": "Xavier Wilke"
                }
            }
        },
        {
            "id": "cInT6/fV1EgFYFQAAAAAAA==",
            "access": {},
            "activityDateTime": "2017-07-29T16:23:35Z",
            "actor": {
                "user": {
                    "displayName": "Judith Clemons"
                }
            }
        },
        {
            "id": "EBJa0vPV1EjFX1QAAAAAAA==",
            "access": {},
            "activityDateTime": "2017-07-28T20:14:14Z",
            "actor": {
                "user": {
                    "displayName": "Misty Suarez"
                }
            }
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/itemactivity-list?view=graph-rest-beta&accept=text/markdown)
