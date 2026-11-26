---
ms.date: 2025-03-27T00:00:00.0000000Z
updated_at: 2025-10-29T01:33:00.0000000Z
git_commit_id: 22e9e619d84834942984ba1bf3bd78bca0e20d57
---

# Create engagementRoleMember - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [engagementRoleMember](resources/engagementrolemember) object that assigns a Viva Engage role to a user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EngagementRole.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EngagementRole.ReadWrite.All | Not available. |

## HTTP request

```http
POST /employeeExperience/roles/{engagementRoleId}/members
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [engagementRoleMember](resources/engagementrolemember) object.

You can specify the following properties when you create an **engagementRoleMember**.

| Property | Type | Description |
| --- | --- | --- |
| createdDateTime | DateTimeOffset | The date and time when the role was assigned to the user. The timestamp type represents date and time information using ISO 8601 format and is always in UTC. For example, midnight UTC on Jan 1, 2014 is `2014-01-01T00:00:00Z`. |
| userId | String | The Microsoft Entra ID of the user who has the role assigned. |

## Response

If successful, this method returns a `201 Created` response code and an [engagementRoleMember](resources/engagementrolemember) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/employeeExperience/roles/a40473a5-0fb4-a250-e029-f6fe33d07733/members
Content-Type: application/json

{
  "user@odata.bind": "https://graph.microsoft.com/beta/users('e8d9f6a2-1c34-4b7a-9f11-2a4d8b7c9e01')"
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.engagementRoleMember",
  "id": "a40473a5-0fb4-a250-e029-f6fe33d07733",
  "userId": "e8d9f6a2-1c34-4b7a-9f11-2a4d8b7c9e01",
  "createdDateTime": "2025-09-22T14:03:00Z"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/engagementrole-post-members?view=graph-rest-1.0&accept=text/markdown)
