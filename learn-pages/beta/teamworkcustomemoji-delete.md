---
ms.date: 2026-09-28T00:00:00.0000000Z
updated_at: 2026-10-30T00:40:00.0000000Z
git_commit_id: 482601fcb0811f657b2ec703457c852c044e0574
---

# Delete teamworkCustomEmoji - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [custom emoji](resources/teamworkcustomemoji) by display name from the teamwork messaging of the organization.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamworkCustomEmoji.Create | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TeamworkCustomEmoji.Create.All | Not available. |

## HTTP request

```http
DELETE /teamwork/messaging/customEmojis/{displayName}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| displayName | String | The unique display name of the custom emoji. |

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

```msgraph
DELETE https://graph.microsoft.com/beta/teamwork/messaging/customEmojis/low-battery
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```