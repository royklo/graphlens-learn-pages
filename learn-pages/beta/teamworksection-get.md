---
ms.date: 2026-03-08T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# Get teamworkSection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties of a [section](resources/teamworksection) in a user's [teamwork](resources/userteamwork).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamworkSection.Read | TeamworkSection.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TeamworkSection.Read.All | TeamworkSection.ReadWrite.All |

## HTTP request

```http
GET /users/{user-id}/teamwork/sections/{teamworkSection-id}
```

## Optional query parameters

This method supports the `$expand` OData query parameter to help customize the response. Only the **items** relationship can be expanded, and only one level of expansion is supported. For more information, see [OData query parameters](/en-us/graph/query-parameters).

When `$expand=items` is specified, the response includes the **items** collection inline on the section:

- For a [user-defined section](resources/teamworksection#sectiontype-values), the **items** collection contains the chats, channels, meetings, and communities organized within the section.
- For a [system-defined section](resources/teamworksection#system-defined-sections), the **items** collection is always returned as an empty array (`[]`). System-defined section contents aren't exposed through the public Graph API.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| If-None-Match | The value of the **@microsoft.graph.sectionsVersion** annotation returned when you [list sections](userteamwork-list-sections), or the **@odata.etag** value from any previously retrieved [section](resources/teamworksection). If the section hierarchy didn't change, this header returns a `304 Not Modified` response code. Optional. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [teamworkSection](resources/teamworksection) object in the response body. If the `If-None-Match` header is provided and the resource didn't change, this method returns a `304 Not Modified` response.

## Examples

### Example 1: Get a section

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/users/10f8c3a6-3e2a-4e8b-9c7d-5a4b6c8d9e0f/teamwork/sections/a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json
ETag: "1742515200"

{
  "@odata.type": "#microsoft.graph.teamworkSection",
  "@odata.etag": "\"1742515200\"",
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "displayName": "Favorites",
  "displayIcon": {
    "iconType": "⭐",
    "displayName": "Star",
    "contentUrl": null,
    "skinTone": null
  },
  "sectionType": "userDefined",
  "sortType": "mostRecent",
  "isExpanded": true,
  "isHierarchicalViewEnabled": false,
  "createdDateTime": "2025-01-15T10:30:00Z",
  "lastModifiedDateTime": "2025-03-01T14:22:00Z"
}
```

### Example 2: Get a user-defined section with items expanded

The following example uses `$expand=items` to return the section together with its items collection in a single request.

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/users/10f8c3a6-3e2a-4e8b-9c7d-5a4b6c8d9e0f/teamwork/sections/a1b2c3d4-e5f6-7890-abcd-ef1234567890?$expand=items
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json
ETag: "1742515200"

{
  "@odata.type": "#microsoft.graph.teamworkSection",
  "@odata.etag": "\"1742515200\"",
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "displayName": "Favorites",
  "sectionType": "userDefined",
  "sortType": "mostRecent",
  "isExpanded": true,
  "isHierarchicalViewEnabled": false,
  "createdDateTime": "2025-01-15T10:30:00Z",
  "lastModifiedDateTime": "2025-03-01T14:22:00Z",
  "items": [
    {
      "@odata.type": "#microsoft.graph.teamworkSectionItem",
      "id": "19:d5b2c3a4-e6f7-8901-abcd-ef3456789012@thread.v2",
      "itemType": "chat",
      "createdDateTime": "2025-02-10T09:15:00Z",
      "lastModifiedDateTime": "2025-03-05T11:30:00Z"
    },
    {
      "@odata.type": "#microsoft.graph.teamworkSectionItem",
      "id": "19:e6f7a8b9-0123-4567-89ab-cdef01234567@thread.tacv2",
      "itemType": "channel",
      "createdDateTime": "2025-01-20T14:00:00Z",
      "lastModifiedDateTime": "2025-03-01T08:45:00Z"
    }
  ]
}
```

### Example 3: Get a system-defined section with items expanded

The following example uses `$expand=items` on a system-defined section. The **items** collection is returned as an empty array because system-defined section contents aren't exposed through the public Graph API.

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/users/10f8c3a6-3e2a-4e8b-9c7d-5a4b6c8d9e0f/teamwork/sections/b2c3d4e5-f6a7-8901-bcde-f12345678901?$expand=items
```

---

#### Response

```http
HTTP/1.1 200 OK
Content-type: application/json
ETag: "1742515200"

{
  "@odata.type": "#microsoft.graph.teamworkSection",
  "@odata.etag": "\"1742515200\"",
  "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "displayName": "TeamsAndChannels",
  "sectionType": "systemDefined",
  "sortType": "nameAlphabetical",
  "isExpanded": true,
  "isHierarchicalViewEnabled": true,
  "createdDateTime": "2024-06-10T08:00:00Z",
  "lastModifiedDateTime": "2025-02-28T16:45:00Z",
  "items": []
}
```