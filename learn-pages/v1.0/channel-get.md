---
ms.date: 2024-09-16T00:00:00.0000000Z
updated_at: 2026-05-19T23:46:00.0000000Z
git_commit_id: a5c8b1210f68b245c1fd9ced67706a9de173edca
---

# Get channel - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Retrieve the properties and relationships of a [channel](resources/channel).

This method supports federation. Only a user who is a member of the shared channel can retrieve channel information.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

This API supports admin permissions. Microsoft Teams service admins can access teams that they aren't a member of.

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Channel.ReadBasic.All | ChannelSettings.ReadWrite.All, ChannelSettings.Read.All, Directory.Read.All, Directory.ReadWrite.All, Group.Read.All, Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ChannelSettings.Read.Group | ChannelSettings.ReadWrite.Group, Channel.ReadBasic.All, ChannelSettings.Read.All, ChannelSettings.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All, Group.Read.All, Group.ReadWrite.All |

Note

- The ChannelSettings.Read.Group and ChannelSettings.ReadWrite.Group permissions use [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent).
- The Group.Read.All, Group.ReadWrite.All, Directory.Read.All, and Directory.ReadWrite.All permissions are supported only for backward compatibility. We recommend that you update your solutions to use an alternative permission listed in the previous table and avoid using these permissions going forward.

## HTTP request

```http
GET /teams/{team-id}/channels/{channel-id}
```

## Optional query parameters

This method supports the `$filter` and `$select`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

### Use $select for better performance

Populating the **email** and **summary** property for a channel is an expensive operation that results in slow performance. Use `$select` to exclude the **email** and **summary** property to improve performance.

> 
> **Note**: The summary property can only be retrieved via the `select` parameter, as shown in Example 2 in this topic.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [channel](resources/channel) object in the response body.

## Examples

### Example 1: Get a channel

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/893075dd-2487-4122-925f-022c42e20265/channels/19:561fbdbbfca848a484f0a6f00ce9dbbd@thread.tacv2
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "id": "19:561fbdbbfca848a484f0a6f00ce9dbbd@thread.tacv2",
    "createdDateTime": "2020-05-27T19:22:25.692Z",
    "displayName": "General",
    "description": "AutoTestTeam_20210311_150740.2550_fim3udfdjen9",
    "membershipType": "standard",
    "layoutType": "post",
    "isArchived": false
}
```

### Example 2: Get a channelSummary property

#### Request

The following example shows a request to get the **channelSummary** property.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/893075dd-2487-4122-925f-022c42e20265/channels/19:561fbdbbfca848a484f0a6f00ce9dbbd@thread.tacv2?$select=summary
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#teams('8bb12236-b929-42e0-94a0-1c417466ebf8')/channels(summary)/$entity",
    "summary":{
        "ownersCount":2,
        "membersCount":3,
        "guestsCount":1,
        "hasMembersFromOtherTenants":false
    }
}
```

### Example 3: Get a channel in migration mode

The following example shows how to get a channel in migration mode.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/893075dd-2487-4122-925f-022c42e20265/channels/19:561fbdbbfca848a484f0a6f00ce9dbbd@thread.tacv2
```

---

#### Response

The following example shows the response when the channel is in migration mode.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#teams('893075dd-2487-4122-925f-022c42e20265')/channels/$entity",
  "id": "19:561fbdbbfca848a484f0a6f00ce9dbbd@thread.tacv2",
  "displayName": "Migration Channel",
  "description": "Channel created in migration mode.",
  "isFavoriteByDefault": null,
  "email": "",
  "webUrl": "https://teams.microsoft.com/l/channel/19%3A561fbdbbfca848a484f0a6f00ce9dbbd%40thread.tacv2/Migration%20Channel?groupId=893075dd-2487-4122-925f-022c42e20265&tenantId=139d16b4-7223-43ad-b9a8-674ba63c7924",
  "membershipType": "private",
  "isArchived": false,
  "createdDateTime": "2020-05-27T19:22:25.692Z",
  "migrationMode": "inProgress",
  "originalCreatedDateTime": "2020-05-28T10:00:00Z"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/channel-get?view=graph-rest-beta&accept=text/markdown)
