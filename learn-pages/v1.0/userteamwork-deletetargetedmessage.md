---
ms.date: 2026-08-04T00:00:00.0000000Z
updated_at: 2026-08-12T02:54:00.0000000Z
git_commit_id: 932d84255622a8d5b3f35ec5830a20db006210db
---

# userTeamwork: deleteTargetedMessage - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Delete a specific [targeted message](resources/targetedchatmessage) from a channel context. Teams administrators can use this API to remove targeted messages by providing the message ID, team ID, and channel ID.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamworkTargetedMessage.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /users/{user-id | userPrincipalName}/teamwork/deleteTargetedMessage
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| channelId | String | The unique identifier of the channel where the targeted message was sent. Required. |
| messageId | String | The unique identifier of the targeted message to delete. This ID is unique within the context of the specified channel and user. Required. |
| teamId | String | The unique identifier of the team that contains the channel where the targeted message was sent. Required. |

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/f47b5f54-6968-4706-a522-31e842b12345/teamwork/deleteTargetedMessage
Content-Type: application/json

{
  "teamId": "9dda0ae1-e007-4a1d-81ec-2cf4b1274610",
  "channelId": "19:eeaa4e946d674c4f8d4dded613780f45@thread.v2",
  "messageId": "1580849738240"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/userteamwork-deletetargetedmessage?view=graph-rest-beta&accept=text/markdown)
