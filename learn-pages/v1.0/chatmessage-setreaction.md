---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2024-11-27T15:54:00.0000000Z
git_commit_id: 9598b2270586b035db801cc85f47ccc08bccb0f9
---

# chatMessage: setReaction - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Set a reaction to a single [chatMessage](resources/chatmessage) or a [chat message reply](resources/chatmessage) in a [channel](resources/channel) or a [chat](resources/chat).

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

To set a reaction to a **chatMessage** in a **channel**:

```http
POST /teams/{teamsId}/channels/{channelId}/messages/{chatMessageId}/setReaction
POST /teams/{teamId}/channels/{channelId}/messages/{messageId}/replies/{replyId}/setReaction
```

To set a reaction to a **chatMessage** in a **chat**:

```http
POST /chats/{chatsId}/messages/{chatMessageId}/setReaction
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

### Example 1: Set a reaction to a chat message

#### Request

```http
POST https://graph.microsoft.com/v1.0/chats/chatId/messages/messageId/setReaction
{
  "reactionType": "💘"
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Set a reaction to a message in a channel

#### Request

```http
POST https://graph.microsoft.com/v1.0/teams/teamsid/channels/channelId/messages/messageId/setReaction
{
  "reactionType": "💘"
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Set a reaction to a reply message

#### Request

```http
POST https://graph.microsoft.com/v1.0/teams/teamsid/channels/channelId/messages/messageId/replies/replyId/setReaction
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

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/chatmessage-setreaction?view=graph-rest-beta&accept=text/markdown)
