---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2026-08-28T20:30:00.0000000Z
git_commit_id: 4a9839ac5cd1094741ce81ff85b00321fbe31f50
---

# event: accept - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Accept the specified [event](resources/event) in a user [calendar](resources/calendar).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Calendars.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Calendars.ReadWrite | Not available. |
| Application | Calendars.ReadWrite | Not available. |

## HTTP request

```http
POST /me/events/{id}/accept
POST /users/{id | userPrincipalName}/events/{id}/accept

POST /me/calendar/events/{id}/accept
POST /users/{id | userPrincipalName}/calendar/events/{id}/accept

POST /me/calendars/{id}/events/{id}/accept
POST /users/{id | userPrincipalName}/calendars/{id}/events/{id}/accept

POST /me/calendarGroups/{id}/calendars/{id}/events/{id}/accept
POST /users/{id | userPrincipalName}/calendarGroups/{id}/calendars/{id}/events/{id}/accept
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | string | Nature of the data in the body of an entity. Required. |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| comment | String | Text included in the response. Optional. |
| sendResponse | Boolean | `true` if a response is to be sent to the organizer; otherwise, `false`. Optional. Default is `true`. |

## Response

If successful, this method returns `202 Accepted` response code. It doesn't return anything in the response body.

## Example

The following example shows how to call this API.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/events/{id}/accept
Content-type: application/json

{
  "comment": "comment-value",
  "sendResponse": true
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 202 Accepted
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/event-accept?view=graph-rest-1.0&accept=text/markdown)
