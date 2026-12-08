---
updated_at: 2025-07-23T10:06:00.0000000Z
---

# Delete conversation - Microsoft Graph v1.0

Namespace: microsoft.graph

Delete conversation.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | Group.ReadWrite.All |

## HTTP request

```http
DELETE /groups/{id}/conversations/{id}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Example

### Request

Here's an example of the request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/v1.0/groups/{id}/conversations/{id}
```

---

### Response

Here's an example of the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/conversation-delete?view=graph-rest-beta&accept=text/markdown)
