---
ms.date: 2024-06-21T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# message: send - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Send an existing draft message.

The draft message can be a new message [draft](user-post-messages), [reply draft](message-createreply), [reply-all draft](message-createreplyall), or a [forward draft](message-createforward).

This method saves the message in the **Sent Items** folder.

Alternatively, [send a new message](user-sendmail) in a single operation.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Mail.Send | Not available. |
| Delegated (personal Microsoft account) | Mail.Send | Not available. |
| Application | Mail.Send | Not available. |

## HTTP request

```http
POST /me/messages/{id}/send
POST /users/{id | userPrincipalName}/messages/{id}/send
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Length | number | 0. Required. |

## Request body

Since this method sends an already existing draft message, specifying a request body is not necessary.

## Response

If successful, this method returns `202 Accepted` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Send an existing draft message

The following example shows how to call this API.

##### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/me/messages/{id}/send
```

---

##### Response

The following example shows the response.

```http
HTTP/1.1 202 Accepted
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/message-send?view=graph-rest-beta&accept=text/markdown)
