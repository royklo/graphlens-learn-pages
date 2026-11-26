---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Create todoTaskList - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Create a new lists object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | Tasks.ReadWrite |
| Delegated (personal Microsoft account) | Tasks.ReadWrite |
| Application | Tasks.ReadWrite.All |

## HTTP request

```http
POST /me/todo/lists
POST /users/{id|userPrincipalName}/todo/lists
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [todoTaskList](resources/todotasklist) object.

The following table lists the properties that are required when you create the [todoTaskList](resources/todotasklist).

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Field indicating title of the task list. |

## Response

If successful, this method returns a `201 Created` response code and a [todoTaskList](resources/todotasklist) object in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/me/todo/lists
Content-Type: application/json

{
  "displayName": "Travel items"
}
```

---

### Response

**Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.todoTaskList",
  "id": "AAMkADIyAAAhrbPWAAA=",
  "displayName": "Travel items",
  "isOwner": true,
  "isShared": false,
  "wellknownListName": "none"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/todo-post-lists?view=graph-rest-beta&accept=text/markdown)
