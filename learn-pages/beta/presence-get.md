---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 28736242403a674a08077ed942930171d7db38d9
---

# Get presence - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a user's [presence](resources/presence) information.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Presence.Read | Presence.Read.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Presence.Read.All | Presence.ReadWrite.All |

Note

You can't use application permissions to access APIs under the `/me` path.

## HTTP Request

```http
GET /users/{id}/presence
GET /communications/presences/{id}
GET /me/presence
```

Note

- You must pass the user's ID to get their presence information.
- When you call `GET /users/{id}/presence` or `GET /communications/presences/{id}`, replace `{id}` with the user’s GUID.
- For examples on how to get the unique identifier for a user, see [Get user](user-get).

## Request Headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [presence](resources/presence) object in the response body.

## Examples

### Example 1: Get your own presence information

The following example shows how to get your own presence information. This operation requires the Presence.Read permission.

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/presence
```

---

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "fa8bf3dc-eca7-46b7-bad1-db199b62afc3",
  "availability": "Available",
  "activity": "Available",
  "outOfOfficeSettings": {
    "message": null,
    "isOutOfOffice": false
  },
  "workLocation": {
    "workLocationType": "office",
    "source": "automatic",
    "placeId": "eb706f15-137e-4722-b4d1-b601481d9251"
  },
  "sequenceNumber": "A0129311063"
}
```

### Example 2: Get another user's presence using the users endpoint

The following example shows how to get the presence information for another user using `/users/{id}/presence`. This operation requires the `Presence.Read.All` permission.

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/users/66825e03-7ef5-42da-9069-724602c31f6b/presence
```

---

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "66825e03-7ef5-42da-9069-724602c31f6b",
  "availability": "DoNotDisturb",
  "activity": "Presenting",
  "outOfOfficeSettings": {
    "message": null,
    "isOutOfOffice": false
  },
  "sequenceNumber": "A0129311063"
}
```

### Example 3: Get another user's presence using the communications endpoint

The following example shows how to get the presence information for another user using `/communications/presences/{id}`. This operation requires the `Presence.Read.All` permission.

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/communications/presences/dc74d9bb-6afe-433d-8eaa-e39d80d3a647
```

---

#### Response

```http
HTTP/1.1 200 OK

{
  "id": "dc74d9bb-6afe-433d-8eaa-e39d80d3a647",
  "availability": "Away",
  "activity": "BeRightBack",
  "outOfOfficeSettings": {
    "message": null,
    "isOutOfOffice": false
  },
  "sequenceNumber": "A0129311063"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/presence-get?view=graph-rest-1.0&accept=text/markdown)
