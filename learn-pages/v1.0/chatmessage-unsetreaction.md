---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2024-11-23T02:13:00.0000000Z
git_commit_id: d797243f2c9ab27f698f35ebea0b72fac5ceecff
---

# chatMessage: unsetReaction - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Unset a reaction to a single [chatMessage](resources/chatmessage) or a [chat message reply](resources/chatmessage) in a [channel](resources/channel) or a [chat](resources/chat).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

### Permissions for channel

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | ChannelMessage.Send |
| Delegated (personal Microsoft account) | Not supported. |
| Application | Not supported. |

### Permissions for chat

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | Chat.ReadWrite, ChatMessage.Send |
| Delegated (personal Microsoft account) | Not supported. |
| Application | Not supported. |

## HTTP request

To unset a reaction to a **chatMessage** in a **channel**:

```http
POST /teams/{teamsId}/channels/{channelId}/messages/{chatMessageId}/unsetReaction
POST /teams/{teamId}/channels/{channelId}/messages/{messageId}/replies/{replyId}/unsetReaction
```

To unset a reaction to a **chatMessage** in a **chat**:

```http
POST /chats/{chatId}/messages/{chatMessageId}/unsetReaction
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply the **reactionType** as unicode.

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Example 1: Unset a reaction to a chat message

#### Request

```http
POST https://graph.microsoft.com/v1.0/chats/chatId/messages/messageId/unsetReaction
{
  "reactionType": "💘"
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Unset a reaction to a message in a channel

#### Request

```http
POST https://graph.microsoft.com/v1.0/teams/teamsid/channels/channelId/messages/messageId/unsetReaction
{
  "reactionType": "💘"
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Unset a reaction to a message reply

#### Request

```http
POST https://graph.microsoft.com/v1.0/teams/teamsid/channels/channelId/messages/messageId/replies/replyId/unsetReaction
{
  "reactionType": "💘"
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/chatmessage-unsetreaction?view=graph-rest-beta&accept=text/markdown)
