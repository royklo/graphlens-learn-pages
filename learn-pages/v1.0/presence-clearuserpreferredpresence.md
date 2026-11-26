---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-07-30T00:58:00.0000000Z
git_commit_id: 6fbddc29a2af58ea42d33ab95a8f1b84a282be08
---

# presence: clearUserPreferredPresence - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Clear the preferred availability and activity status for a user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Presence.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Presence.ReadWrite.All | Not available. |

## HTTP request

```http
POST /users/{id}/presence/clearUserPreferredPresence
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply an empty JSON object `{}` for this method.

## Response

If successful, this method returns a `200 OK` response code.

## Examples

### Request

The following example shows a request that clears the preferred availability and activity status for a user.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/v1.0/users/fa8bf3dc-eca7-46b7-bad1-db199b62afc3/presence/clearUserPreferredPresence
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/presence-clearuserpreferredpresence?view=graph-rest-beta&accept=text/markdown)
