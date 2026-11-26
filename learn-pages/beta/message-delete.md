---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2026-10-07T06:16:00.0000000Z
git_commit_id: c6cac05655e394ce35d8b25f540aecc5cfaf4cff
---

# Delete message - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a message in the specified user's mailbox, or delete a relationship of the message.

For example, you can delete a specific [@-mention](resources/mention) of the specified user in the message.

> 
> **Note** You may not be able to delete items in the recoverable items deletions folder (represented by the [well-known folder name](resources/mailfolder)`recoverableitemsdeletions`). See [Deleted item retention](/en-us/exchange/policy-and-compliance/recoverable-items-folder/recoverable-items-folder#deleted-item-retention) and [Clean up deleted items](/en-us/exchange/policy-and-compliance/recoverable-items-folder/clean-up-deleted-items) for more information.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Mail.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Mail.ReadWrite | Not available. |
| Application | Mail.ReadWrite | Not available. |

## HTTP request

To delete the specified message:

```http
DELETE /me/messages/{id}
DELETE /users/{id | userPrincipalName}/messages/{id}
DELETE /me/mailFolders/{id}/messages/{id}
DELETE /users/{id | userPrincipalName}/mailFolders/{id}/messages/{id}
```

To delete a specific [mention](resources/mention) in a message:

```http
DELETE /me/messages/{id}/mentions/{id}
DELETE /users/{id | userPrincipalName}/messages/{id}/mentions/{id}
DELETE /me/mailFolders/{id}/messages/{id}/mentions/{id}
DELETE /users/{id | userPrincipalName}/mailFolders/{id}/messages/{id}/mentions/{id}
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

Note

When the target message physically resides in an auxiliary (autoexpanded) archive mailbox, this API might return a redirect response that points to the correct mailbox endpoint. For details, see [Handle archive mailbox redirects](/en-us/graph/handle-archive-mailbox-redirects).

## Example

##### Request 1

The first example deletes the specified message.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/messages/{id}
```

---

##### Response 1

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

##### Request 2

The next example deletes a certain **mention** in the specified message.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/messages/{id}/mentions/{id}
```

---

##### Response 2

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/message-delete?view=graph-rest-1.0&accept=text/markdown)
