---
ms.date: 2026-03-08T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# List items - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the list of [items](resources/teamworksectionitem) in a [section](resources/teamworksection) of a user's [teamwork](resources/userteamwork).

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
GET /users/{user-id}/teamwork/sections/{teamworkSection-id}/items
```

## Optional query parameters

This method doesn't support [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [teamworkSectionItem](resources/teamworksectionitem) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/users/10f8c3a6-3e2a-4e8b-9c7d-5a4b6c8d9e0f/teamwork/sections/a1b2c3d4-e5f6-7890-abcd-ef1234567890/items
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
  "value": [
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
    },
    {
      "@odata.type": "#microsoft.graph.teamworkSectionItem",
      "id": "19:meeting_ZmY3NTg2ODEtYTFiNi00OTI4LWFmZTctODRhMTI1NjRkNWRm@thread.v2",
      "itemType": "meeting",
      "createdDateTime": "2025-03-01T16:00:00Z",
      "lastModifiedDateTime": "2025-03-01T16:00:00Z"
    }
  ]
}
```