---
ms.date: 2025-07-18T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# List assignments for usageRight - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.cloudLicensing

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [assignment](resources/cloudlicensing-assignment) objects which combine to form this [usageRight](resources/cloudlicensing-usageright), including both direct assignments and assignments inherited through group membership.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

Permissions to list **usageRight** assignments for a user:

```http
GET /me/cloudLicensing/usageRights/{usageRightId}/assignments
GET /users/{userId}/cloudLicensing/usageRights/{usageRightId}/assignments
```

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | User-CloudLicensing.Read | User-CloudLicensing.Read.All, Group-CloudLicensing.Read, Group-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | User-CloudLicensing.Read.All | Group-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |

Permissions to list **usageRight** assignments for a group:

```http
GET /groups/{groupId}/cloudLicensing/usageRights/{usageRightId}/assignments
```

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Group-UsageRight.Read.All | Directory.Read.All, Directory.ReadWrite.All, Group-CloudLicensing.Read, Group-CloudLicensing.Read.All, Group.Read.All, Group.ReadWrite.All, User.Read.All, User.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Group-UsageRight.Read.All | Directory.Read.All, Directory.ReadWrite.All, Group-CloudLicensing.Read.All, Group.Read.All, Group.ReadWrite.All, User.Read.All, User.ReadWrite.All |

## HTTP request

To list assignments for the signed-in user using delegated (`/me`) permissions:

```http
GET /me/cloudLicensing/usageRights/{usageRightId}/assignments
```

To list assignments using either delegated or application permissions:

```http
GET /groups/{groupId}/cloudLicensing/usageRights/{usageRightId}/assignments
GET /users/{userId}/cloudLicensing/usageRights/{usageRightId}/assignments
```

## Optional query parameters

This method supports the `$select`, `$top`, and `$expand` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.cloudLicensing.assignment](resources/cloudlicensing-assignment) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/me/cloudLicensing/usageRights/7e452304-0a58-40d6-8fd2-2afe92d26a3a/assignments
```

---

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
      "@odata.type": "#microsoft.graph.cloudLicensing.assignment",
      "id": "405ee855-dd74-f695-8d7e-be35a6788fe8",
      "disabledServicePlanIds": [
        "5e62787c-c316-451f-b873-1d05acd4d12c"
      ]
    }
  ]
}
```