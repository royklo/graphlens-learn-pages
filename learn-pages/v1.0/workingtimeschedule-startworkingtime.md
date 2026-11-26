---
ms.date: 2024-09-25T00:00:00.0000000Z
updated_at: 2025-12-16T03:36:00.0000000Z
git_commit_id: e18841b8f7a97ce0b0c644793d56f06d56fd822f
---

# workingTimeSchedule: startWorkingTime - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Trigger the policies associated with the start of working hours for a specific user.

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
| Application | Schedule-WorkingTime.ReadWrite.All | Not available. |

## HTTP request

```http
POST /users/{userId}/solutions/workingTimeSchedule/startWorkingTime
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| userId | String | ID of the user whose working hours started. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `202 Accepted` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/ccdf8279-8a3f-4c10-af1a-4a7f46b1489f/solutions/workingTimeSchedule/startWorkingTime
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 202 Accepted
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/workingtimeschedule-startworkingtime?view=graph-rest-beta&accept=text/markdown)
