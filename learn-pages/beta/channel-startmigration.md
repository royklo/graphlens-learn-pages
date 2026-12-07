---
ms.date: 2025-06-12T00:00:00.0000000Z
updated_at: 2026-05-16T16:53:00.0000000Z
git_commit_id: 1a8292314ecc0da10f7a05a80eb8ad7e62902267
---

# channel: startMigration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Start the migration of external messages by enabling migration mode in an existing [channel](resources/channel). Import operations were limited to newly created standard channels that were in an empty state. For more information, see [Import third-party platform messages to Teams using Microsoft Graph](/en-us/microsoftteams/platform/graph-api/import-messages/import-external-messages-to-teams).

Users are also allowed to define a minimum timestamp for content to be migrated, allowing them to import messages from the past. The provided timestamp must be older than the current **createdDateTime** for a [channel](resources/channel). The provided timestamp is used to replace the existing **createdDateTime** of the [channel](resources/channel).

Note

- The application that calls **startMigration** owns the migration session end to end. The same application must call [import message](channel-post-messages#example-2-import-a-message) and [completeMigration](channel-completemigration) for the same thread. No other application can invoke these APIs on the thread until the owning application completes the migration.
- Once a channel enters migration mode, a banner is displayed in the Teams client that indicates the conversation is in import mode. This banner remains visible until migration is completed by [completeMigration](channel-completemigration).

This API supportes the following channel types.

| Entities | Sub type | Migration mode support | Notes |
| --- | --- | --- | --- |
| Channels | Standard, Private, Shared | New and existing | Channels must be created or already be in migration mode. |

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Teamwork.Migrate.All | Not available. |

## HTTP request

```http
POST  /teams/{team-id}/channels/{channel-id}/startMigration
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Optional |

## Request body

In the request body, supply a JSON representation of the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| conversationCreationDateTime | DateTimeOffset | The minimum timestamp for the messages to be migrated. The timestamp must be older than the current **createdDateTime** of the channel. If not provided, the current date and time is used. |

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Start the migration on an existing channel with a specific timestamp

The following example shows how to start the migration on an existing channel with a specific timestamp.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/beta/teams/57fb72d0-d811-46f4-8947-305e6072eaa5/channels/19:4b6bed8d24574f6a9e436813cb2617d8@thread.tacv2/startMigration
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Start the migration when a channel is already in migration mode

The following example shows how to start the migration when a channel is already in migration mode. This request fails with a `400 Bad Request` response.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/beta/teams/57fb72d0-d811-46f4-8947-305e6072eaa5/channels/19:4b6bed8d24574f6a9e436813cb2617d8@thread.tacv2/startMigration
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/channel-startmigration?view=graph-rest-1.0&accept=text/markdown)
