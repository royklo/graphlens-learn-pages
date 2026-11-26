---
ms.date: 2025-10-23T00:00:00.0000000Z
updated_at: 2026-03-24T16:02:00.0000000Z
git_commit_id: 55c203565b34a91b9db0970f4c9a7bc02e06019f
---

# presence: clearAutomaticLocation - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Clear the automatic work location signal for a [user](resources/user). After clearing, the user’s final aggregated work location is recomputed according to the precedence rules:

- Precedence: manual &gt; automatic &gt; scheduled
- If a manual location is set, clearing the automatic signal doesn't change the final location because the manual location still takes precedence.
- If no manual location is set, the final location falls back to the scheduled signal (calendar working hours and location – WHL) for the current segment, or to none if there's no scheduled signal.

Use this operation when you need to remove the current autodetected signal without affecting manual or scheduled layers.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Presence.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /me/presence/clearAutomaticLocation
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `200 OK` response code. It doesn't return anything in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/presence/clearAutomaticLocation
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/presence-clearautomaticlocation?view=graph-rest-1.0&accept=text/markdown)
