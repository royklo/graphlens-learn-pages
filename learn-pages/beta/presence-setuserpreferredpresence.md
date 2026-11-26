---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# presence: setUserPreferredPresence - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Set the preferred availability and activity status for a user. If the preferred presence of a user is set, the user's presence is the preferred presence.

Preferred presence takes effect only when there is at least one [presence session](/en-us/graph/cloud-communications-manage-presence-state#presence-sessions) of the user. Otherwise, the user's presence stays as Offline.

A presence session can be created as a result of a successful [setPresence](presence-setpresence) operation, or if the user is signed in on a Teams client.

Read more about [presence sessions](/en-us/graph/cloud-communications-manage-presence-state#presence-sessions) and their [time-out and expiration](/en-us/graph/cloud-communications-manage-presence-state#timeout-expiration-and-keep-alive).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Presence.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Presence.ReadWrite.All | Not available. |

## HTTP Request

```http
POST /users/{id}/presence/setUserPreferredPresence
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| availability | string | The base presence information. |
| activity | string | The supplemental information to availability. |
| expirationDuration | duration | The expiration of the app presence session. The value is represented in ISO 8601 format for durations.If not provided, a default expiration will be applied:DoNotDisturb or Busy: expires in 1 dayAll others: expires in 7 days |

Supported combinations of **availability** and **activity** are:

| availability | activity | Description |
| --- | --- | --- |
| Available | Available | Set the user preferred presence as Available. |
| Busy | Busy | Set the user preferred presence as Busy. |
| DoNotDisturb | DoNotDisturb | Set the user preferred presence as DoNotDisturb. |
| BeRightBack | BeRightBack | Set the user preferred presence as BeRightBack. |
| Away | Away | Set the user preferred presence as Away. |
| Offline | OffWork | Set the user preferred presence as Offline. |

## Response

If successful, this method returns a `200 OK` response code.

## Examples

The following request sets the user preferred presence as DoNotDisturb for user `fa8bf3dc-eca7-46b7-bad1-db199b62afc3`, with the expiration of 8 hours.

#### Request

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/beta/users/fa8bf3dc-eca7-46b7-bad1-db199b62afc3/presence/setUserPreferredPresence
Content-Type: application/json

{
  "availability": "DoNotDisturb",
  "activity": "DoNotDisturb",
  "expirationDuration": "PT8H"
}
```

---

#### Response

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/presence-setuserpreferredpresence?view=graph-rest-1.0&accept=text/markdown)
