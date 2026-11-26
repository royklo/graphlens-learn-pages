---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-05-16T16:53:00.0000000Z
git_commit_id: e1c296b2da63c7f71fed489a9fe2427be84c431a
---

# channel: completeMigration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Complete migration on existing [channels](resources/channel) or new channels. Complete migration operations were initially restricted to newly created standard channels using migration templates specifically designed for the initial migration process. For more information, see [Import third-party platform messages to Teams using Microsoft Graph](/en-us/microsoftteams/platform/graph-api/import-messages/import-external-messages-to-teams).

Consider the following points when completing migration for new and existing channels:

- When a channel is created in migration mode for the initial import flow, the property **migrationMode** for a [channel](resources/channel) in a team is updated to `completed` instead of being dropped, and the state is permanently marked for chats or channels. Migration mode is a special state that prevents certain operations, such as sending messages and adding members, during the data migration process. The parent team isn't marked with migration mode, as teams can't enter migration mode; only their child channels (general, standard, private, and shared) can.
- For *existing* channels that are already in migration mode, the API completes the message migration process by updating **migrationMode** to `completed` for a [channel](resources/channel) in a team.
- The application that calls **completeMigration** must be the same application that initiated the migration session by calling [startMigration](channel-startmigration) on the target channel. This is the same application that is allowed to call [import message](channel-post-messages#example-2-import-a-message) during the migration session.
- Calling **completeMigration** removes the import mode banner visible to Teams client users, making the channel fully available again.

After a **completeMigration** request is made for existing or new channels, you can still import more messages into the team by calling [channel: startMigration](channel-startmigration).

This API supportes the following channel types.

| Entities | Sub type | Migration mode support | Notes |
| --- | --- | --- | --- |
| Channels | Standard, Private, Shared | New and existing | Channels must be created or already be in migration mode. |

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Teamwork.Migrate.All | Not available. |

## HTTP request

```http
POST /teams/{team-id}/channels/{channel-id}/completeMigration
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Complete the migration when a channel is in migration mode

The following example shows how to complete the migration when a channel is in migration mode.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/beta/teams/57fb72d0-d811-46f4-8947-305e6072eaa5/channels/19:4b6bed8d24574f6a9e436813cb2617d8@thread.tacv2/completeMigration
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Complete the migration when a channel isn't in migration mode

The following example shows how to complete the migration when a channel isn't in migration mode. This request fails with a `400 Bad Request` response.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/beta/teams/57fb72d0-d811-46f4-8947-305e6072eaa5/channels/19:4b6bed8d24574f6a9e436813cb2617d8@thread.tacv2/completeMigration
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/channel-completemigration?view=graph-rest-1.0&accept=text/markdown)
