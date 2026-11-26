---
ms.date: 2024-10-11T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update pendingExternalUserProfile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a [pendingExternalUserProfile](resources/pendingexternaluserprofile) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PendingExternalUserProfile.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PendingExternalUserProfile.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Extended Directory User Administrator
- Teams Service Administrator

## HTTP request

```http
PATCH /directory/pendingExternalUserProfiles/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [pendingExternalUserProfile](resources/pendingexternaluserprofile) object.

The following table shows the properties that are able to be updated after you create a [pendingExternalUserProfile](resources/pendingexternaluserprofile).

| Property | Type | Description |
| --- | --- | --- |
| address | [physicalOfficeAddress](resources/physicalofficeaddress) | The office address of the pending external user profile. |
| companyName | String | The company name of the pending external user profile. |
| department | String | The department of the pending external user profile. |
| displayName | String | The display name of the pending external user profile. |
| isDiscoverable | Boolean | Represents whether the pending external user profile is discoverable in the directory. |
| isEnabled | Boolean | Represents whether the pending external user profile is enabled in the directory. |
| jobTitle | String | The job title of the external user profile. |
| supervisorId | String | The object id of the supervisor of the pending external user profile. |

## Response

If successful, this method returns a `204 No Content` response code and an updated [pendingExternalUserProfile](resources/pendingexternaluserprofile) object in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/directory/pendingExternalUserProfiles/{id}
Content-Type: application/json

{
  "jobTitle": "Contractor"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```