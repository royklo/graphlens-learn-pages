---
ms.date: 2024-09-18T00:00:00.0000000Z
updated_at: 2025-06-26T03:30:00.0000000Z
git_commit_id: 03c546b221468a1302801bd4c7f4c20b8ab068c5
---

# openShiftChangeRequest: decline - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Decline an [openShiftChangeRequest](resources/openshiftchangerequest) object.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Schedule.ReadWrite.All | Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Schedule.ReadWrite.All | Not available. |

> 
> **Note**: This API supports admin permissions. Users with admin roles can access groups that they are not a member of.

Caution

The support for application permissions in this API is deprecated and will end on January 1, 2026. To decline a request with application permissions, use [scheduleChangeRequest: declineForUser](/en-us/graph/api/schedulechangerequest-declineforuser?view=graph-rest-beta&amp;preserve-view=true) instead.

## HTTP request

```http
POST /teams/{id}/schedule/openShiftChangeRequests/{openShiftChangeRequestId}/decline
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-type | application/json. Required. |
| MS-APP-ACTS-AS (deprecated) | A user ID (GUID). Required only if the authorization token is an application token; otherwise, optional. Until January 1, 2026, this API supports application permissions only when used in combination with the deprecated `MS-APP-ACTS-AS` header. |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| message | String | A custom decline message. |

## Response

If successful, this method returns a `200 OK` response code. It doesn't return anything in the response body.

## Examples

The following example shows how to call this API.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/teams/{id}/schedule/openShiftChangeRequests/{openShiftChangeRequestId}/decline
Content-type: application/json

{
  "message": "message-value"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/openshiftchangerequest-decline?view=graph-rest-beta&accept=text/markdown)
