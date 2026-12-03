---
ms.date: 2024-08-02T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# Get chatMessageHostedContent - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties and relationships of [chatMessageHostedContent](resources/chatmessagehostedcontent) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

### Permissions for channel

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | ChannelMessage.Read.All, Group.Read.All, Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | ChannelMessage.Read.Group, ChannelMessage.Read.All, Group.Read.All, Group.ReadWrite.All |

Note

The Group.Read.All and Group.ReadWrite.All permissionsare supported only for backward compatibility. We recommend that you update your solutions to use an alternative permission listed in the previous table and avoid using these permissions going forward.

### Permissions for chat

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | Chat.Read, Chat.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. |
| Application | ChatMessage.Read.Chat, Chat.Read.All, Chat.ReadWrite.All |

> 
> **Note**: The *ChannelMessage.Read.Group* and *ChatMessage.Read.Chat* permissions use [resource-specific consent](https://aka.ms/teams-rsc).

### Permissions for chat replies

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Chat.Read | Chat.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ChatMessage.Read.Chat | Chat.Read.All, Chat.ReadWrite.All, ChatMessage.Read.All |

## HTTP request

**Get hosted content in a channel message**

```http
GET /teams/{team-id}/channels/{channel-id}/messages/{message-id}/hostedContents/{hosted-content-id}
GET /teams/{team-id}/channels/{channel-id}/messages/{message-id}/replies/{reply-id}/hostedContents/{hosted-content-id}
```

**Get hosted content in a chat message**

```http
GET /chats/{chat-id}/messages/{message-id}/hostedContents/{hosted-content-id}
GET /users/{user-id | user-principal-name}/chats/{chat-id}/messages/{message-id}/hostedContents/{hosted-content-id}
```

**Get hosted content in a chat reply**

```http
GET /chats/{chat-id}/messages/{message-id}/replies/{reply-id}/hostedContents/{hosted-content-id}
GET /chats/{chat-id}/messages/{message-id}/replies/{reply-id}/hostedContents/{hosted-content-id}/$value
```

Use the root message ID as `{message-id}`, the reply ID as `{reply-id}`, and an ID returned by [List hosted content in a chat reply](chatmessage-list-hostedcontents) as `{hosted-content-id}`. Append `/$value` to download the bytes rather than the metadata.

Note

Chat reply endpoints are currently supported only for bot sessions (bot conversations).

## Optional query parameters

This operation doesn't support the [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| ConsistencyLevel | Optional for messages and channel message replies. Set to `eventual` to retrieve hosted content for edited or deleted messages. This option isn't supported on chat reply routes. Hosted content retrieval isn't supported for messages in deleted threads. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and the requested [chatMessageHostedContent](resources/chatmessagehostedcontent) object in the response body.

For chat replies, metadata requests don't populate **contentBytes** or **contentType**. A `/$value` request returns `200 OK` with the raw hosted content bytes in the response body. The `Content-Type` response header identifies the media type.

## Examples

### Example 1: Get hosted content for message in a chat

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/chats/19:2da4c29f6d7041eca70b638b43d45437@thread.v2/messages/1615971548136/hostedContents/aWQ9eF8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNix0eXBlPTEsdXJsPWh0dHBzOi8vdXMtYXBpLmFzbS5za3lwZS5jb20vdjEvb2JqZWN0cy8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNi92aWV3cy9pbWdv
```

---

#### Response

The following example shows the response.

> 
> **Note:**`contentBytes` and `contentType` are always set to null.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#chats('19%3A2da4c29f6d7041eca70b638b43d45437%40thread.v2')/messages('1615971548136')/hostedContents/$entity",
    "id": "aWQ9eF8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNix0eXBlPTEsdXJsPWh0dHBzOi8vdXMtYXBpLmFzbS5za3lwZS5jb20vdjEvb2JqZWN0cy8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNi92aWV3cy9pbWdv",
    "contentBytes": null,
    "contentType": null
}
```

### Example 2: Get hosted content bytes for an image

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/chats/19:2da4c29f6d7041eca70b638b43d45437@thread.v2/messages/1615971548136/hostedContents/aWQ9eF8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNix0eXBlPTEsdXJsPWh0dHBzOi8vdXMtYXBpLmFzbS5za3lwZS5jb20vdjEvb2JqZWN0cy8wLXd1cy1kOS1lNTRmNjM1NWYxYmJkNGQ3ZTNmNGJhZmU4NTI5MTBmNi92aWV3cy9pbWdv/$value
```

---

#### Response

Response contains bytes for the hosted content in the body. `content-type` header specifies the kind of hosted content.

```http
HTTP/1.1 200 OK
Content-type: image/jpeg

{
  "id": "id-value"
}
```

### Example 3: Get hosted content metadata

The following example shows how to get hosted content for a reply to a message in a chat.

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/chats/19:8b13f6c95f8b4e39a2e79fce14f205a1@thread.v2/messages/1757077200000/replies/1757077380000/hostedContents/aWQ9aW1hZ2UtMQ==
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#chats('19:8b13f6c95f8b4e39a2e79fce14f205a1@thread.v2')/messages('1757077200000')/replies('1757077380000')/hostedContents/$entity",
  "id": "aWQ9aW1hZ2UtMQ==",
  "contentBytes": null,
  "contentType": null
}
```

### Example 4: Download the image bytes

The following example shows how to download hosted content bytes for a reply to a message in a chat.

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/chats/19:8b13f6c95f8b4e39a2e79fce14f205a1@thread.v2/messages/1757077200000/replies/1757077380000/hostedContents/aWQ9aW1hZ2UtMQ==/$value
```

#### Response

The response body contains binary PNG image data, represented by the ellipsis in this example.

```http
HTTP/1.1 200 OK
Content-Type: image/png

...
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/chatmessagehostedcontent-get?view=graph-rest-1.0&accept=text/markdown)
