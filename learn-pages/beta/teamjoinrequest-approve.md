---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# teamJoinRequest: approve - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Approve up to 20 pending [requests](resources/teamjoinrequest) to join a [team](resources/team). Each requester is added to the team as a member, and the join request is removed. Only team owners can call this API.

This action returns one [teamJoinRequestActionResult](resources/teamjoinrequestactionresult) for each join request ID. The operation succeeds or fails independently for each join request.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamMember.ReadWriteNonOwnerRole.All | TeamMember.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /teams/{team-id}/joinRequests/approve
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| joinRequestIds | String collection | The IDs of the join requests to approve. The ID of a join request is the Microsoft Entra object ID of the requester. Duplicate IDs are ignored. The maximum number of IDs is 20. Required. |

## Response

If successful, this action returns a `200 OK` response code and a collection of [teamJoinRequestActionResult](resources/teamjoinrequestactionresult) objects in the response body. The **error** property of each result is `null` when the operation succeeded for that join request.

The following table lists the error codes that can be returned in the **error** property of a result.

| Error code | Description |
| --- | --- |
| joinRequestNotFound | No pending join request exists with this ID. The request might already be approved, rejected, or canceled. |
| requesterNotFound | The requester no longer exists in the directory and can't be added. |
| teamMemberLimitReached | The team reached the maximum number of members, so the requester wasn't added. |

This action returns a `400 Bad Request` response code if **joinRequestIds** is empty, contains more than 20 IDs, or contains an ID that isn't a GUID. If the caller isn't a team owner, this action returns a `403 Forbidden` response code.

## Examples

### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/teams/7e5c4b9a-1a2b-4c3d-9e8f-0a1b2c3d4e5f/joinRequests/approve
Content-Type: application/json

{
  "joinRequestIds": [
    "3f2a1b0c-9d8e-4f7a-b6c5-d4e3f2a1b0c9",
    "8a7b6c5d-4e3f-4a1b-9c0d-1e2f3a4b5c6d",
    "1d2e3f4a-5b6c-4d7e-8f9a-0b1c2d3e4f5a"
  ]
}
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.teamJoinRequestActionResult",
      "joinRequestId": "3f2a1b0c-9d8e-4f7a-b6c5-d4e3f2a1b0c9",
      "error": null
    },
    {
      "@odata.type": "#microsoft.graph.teamJoinRequestActionResult",
      "joinRequestId": "8a7b6c5d-4e3f-4a1b-9c0d-1e2f3a4b5c6d",
      "error": {
        "code": "teamMemberLimitReached",
        "message": "The team has reached the maximum number of members."
      }
    },
    {
      "@odata.type": "#microsoft.graph.teamJoinRequestActionResult",
      "joinRequestId": "1d2e3f4a-5b6c-4d7e-8f9a-0b1c2d3e4f5a",
      "error": {
        "code": "joinRequestNotFound",
        "message": "The join request was not found."
      }
    }
  ]
}
```