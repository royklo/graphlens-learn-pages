---
ms.date: 2026-06-10T00:00:00.0000000Z
updated_at: 2026-10-30T00:40:00.0000000Z
git_commit_id: 482601fcb0811f657b2ec703457c852c044e0574
---

# List customEmojis - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [custom emojis](resources/teamworkcustomemoji) available in the teamwork messaging of the organization.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamworkCustomEmoji.Read | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TeamworkCustomEmoji.Read.All | Teamwork.Migrate.All |

## HTTP request

```http
GET /teamwork/messaging/customEmojis
```

## Optional query parameters

This method supports the `$top` and `$filter`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [teamworkCustomEmoji](resources/teamworkcustomemoji) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/teamwork/messaging/customEmojis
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#teamwork/messaging/customEmojis",
    "value": [
        {
            "id": "01ZPGUWVOZAD7SNI6IYPC3QOQWMDMZQO6U",
            "displayName": "thumbsup_custom",
            "contentBytes": "iVBORw0KGgoAAAANSUhEUgAAA...",
            "contentType": "image/png",
            "createdDateTime": "2026-03-15T10:30:00Z",
            "createdBy": {
                "user": {
                    "id": "670374fa-3b0e-4a3b-9d33-0e1bc5ff1956",
                    "displayName": "Adele Vance"
                }
            }
        },
        {
            "id": "01ZPGUWVAYUTD4D6FIV5B2GJQ7V7QX3CFU",
            "displayName": "party_parrot",
            "contentBytes": "R0lGODlhAQABAIAAAAAAAP...",
            "contentType": "image/gif",
            "createdDateTime": "2026-04-20T14:15:00Z",
            "createdBy": {
                "user": {
                    "id": "28c10244-4bad-4fda-993c-f332faef94f0",
                    "displayName": "Alex Wilber"
                }
            }
        }
    ]
}
```