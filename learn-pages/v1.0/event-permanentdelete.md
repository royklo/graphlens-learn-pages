---
ms.date: 2025-01-17T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# event: permanentDelete - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Permanently delete an event and place it in the **purges** folder in the dumpster in the user's mailbox. Email clients such as outlook or outlook on the web can't access permanently deleted items. Unless there's a hold set on the mailbox, the items are permanently deleted after a set period of time.

For more information about item retention, see [Configure deleted item retention and recoverable items quotas](/en-us/exchange/configure-deleted-item-retention-and-recoverable-items-quotas-exchange-2013-help).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Calendars.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Calendars.ReadWrite | Not available. |
| Application | Calendars.ReadWrite | Not available. |

## HTTP request

```http
POST /users/{usersId}/events/{eventId}/permanentDelete
POST /groups/{groupsId}/events/{eventId}/permanentDelete
POST /users/{usersId}/calendarView/{eventId}/permanentDelete
POST /groups/{groupsId}/calendarView/{eventId}/permanentDelete
POST /users/{usersId}/messages/{messageId}/event/permanentDelete
POST /users/{usersId}/messages/{messageId}/event/instances/{eventId}/permanentDelete
POST /users/{usersId}/messages/{messageId}/event/calendar/events/{eventId}/permanentDelete
POST /users/{usersId}/messages/{messageId}/event/exceptionOccurrences/{eventId}/permanentDelete
POST /users/{usersId}/messages/{messageId}/event/calendar/calendarView/{eventId}/permanentDelete
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/b4c80c57-5c59-4a3d-912a-a83985988b82/events/AAasdijs0acjdjlksca=/permanentDelete
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/event-permanentdelete?view=graph-rest-beta&accept=text/markdown)
