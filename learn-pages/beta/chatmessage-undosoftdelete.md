---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# chatMessage: undoSoftDelete - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Undo soft deletion of a single [chatMessage](resources/chatmessage) or a [chat message reply](resources/chatmessage) in a [channel](resources/channel) or a [chat](resources/chat).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

### Permissions for channel

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | ChannelMessage.ReadWrite |
| Delegated (personal Microsoft account) | Not supported |
| Application | Not supported |

> 
> **Note**: Permissions marked with \*\* are supported only for backward compatibility. We recommend that you update your solutions to use an alternative permission listed in the previous table and avoid using these permissions going forward.

### Permissions for chat

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | Chat.ReadWrite |
| Delegated (personal Microsoft account) | Not supported |
| Application | Not supported |

### Permissions for chat replies

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Chat.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

To undo soft deletion of a **chatMessage** in a **channel**:

```http
POST /teams/{teamsId}/channels/{channelId}/messages/{chatMessageId}/undoSoftDelete
POST /teams/{teamId}/channels/{channelId}/messages/{messageId}/replies/{replyId}/undoSoftDelete
```

To undo soft deletion of a **chatMessage** in a **chat**:

```http
POST /users/{userId}/chats/{chatsId}/messages/{chatMessageId}/undoSoftDelete
```

To undo soft deletion of a reply to a message in a **chat**:

```http
POST /chats/{chat-id}/messages/{message-id}/replies/{reply-id}/undoSoftDelete
```

Use the root message ID as `{message-id}` and the deleted reply ID as `{reply-id}`. Use the chat-scoped URL; the user-scoped reply undo-soft-delete URL isn't supported.

Note

Chat reply endpoints are currently supported only for bot sessions (bot conversations).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Example 1: Undo soft deletion of a message in a chat

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/users/8f98f01d-1a73-401a-b9e9-9fd1e6f5e5ap/chats/19:22273db3497f4b32bue61f6e82be21c5@thread.tacv2/messages/1649864053377/undoSoftDelete
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Undo soft deletion of a message in a channel

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/teams/172b0cce-e65d-44ce-9a49-91d9f2e8593a/channels/19:22273db3497f4b32bue61f6e82be21c5@thread.tacv2/messages/1649864053377/undoSoftDelete
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Undo soft deletion of a message of a reply in a channel

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/teams/172b0cce-e65d-44ce-9a49-91d9f2e8593a/channels/19:22273db3497f4b32bue61f6e82be21c5@thread.tacv2/messages/1649864053377/undoSoftDelete
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 4: Restore a reply to a message in a chat

The following example shows how to restore a soft-deleted reply to a message in a chat.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/chats/19:8b13f6c95f8b4e39a2e79fce14f205a1@thread.v2/messages/1757077200000/replies/1757077260000/undoSoftDelete
```

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/chatmessage-undosoftdelete?view=graph-rest-1.0&accept=text/markdown)
