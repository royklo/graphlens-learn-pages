---
ms.date: 2024-06-10T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Create itemEmail - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [itemEmail](resources/itememail) object in a user's [profile](resources/profile).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | User.ReadWrite | AgentIdUser.ReadWrite.All, AgentIdUser.ReadWrite.IdentityParentedBy, User.ReadWrite.All |
| Delegated (personal Microsoft account) | User.ReadWrite | Not available. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /me/profile/emails
POST /users/{id | userPrincipalName}/profile/emails
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [itemEmail](resources/itememail) object.

The following table shows the properties that are possible to set when creating a new [itemEmail](resources/itememail) object in a user's [profile](resources/profile).

| Property | Type | Description |
| --- | --- | --- |
| address | String | The email address itself. |
| allowedAudiences | String | The audiences that are able to see the values contained within the entity. Inherited from [itemFacet](resources/itemfacet). The possible values are: `me`, `family`, `contacts`, `groupMembers`, `organization`, `federatedOrganizations`, `everyone`, `unknownFutureValue`. |
| displayName | String | The name or label a user has associated with a particular email address. |
| inference | [inferenceData](resources/inferencedata) | Contains inference detail if the entity is inferred by the creating or modifying application. Inherited from [itemFacet](resources/itemfacet). |
| source | [personDataSource](resources/persondatasource) | Where the values originated if synced from another service. Inherited from [itemFacet](resources/itemfacet). |
| type | emailType | The type of email address. The possible values are: `unknown`, `work`, `personal`, `main`, `other`. |

## Response

If successful, this method returns a `201 Created` response code and an [itemEmail](resources/itememail) object in the response body.

## Examples

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/profile/emails
Content-Type: application/json

{
  "address": "Innocenty.Popov@adventureworks.com",
}
```

---

### Response

**Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": "0fb4c1e3-c1e3-0fb4-e3c1-b40fe3c1b40f",
  "allowedAudiences": "organization",
  "inference": null,
  "createdDateTime": "2020-07-06T06:34:12.2294868Z",
  "createdBy": {
    "application": null,
    "device": null,
    "user": {
      "displayName": "Innocenty Popov",
      "id": "db789417-4ccb-41d1-a0a9-47b01a09ea49"
    }
  },
  "lastModifiedDateTime": "2020-07-06T06:34:12.2294868Z",
  "lastModifiedBy": {
    "application": null,
    "device": null,
    "user": {
      "displayName": "Innocenty Popov",
      "id": "db789417-4ccb-41d1-a0a9-47b01a09ea49"
    }
  },
  "address": "Innocenty.Popov@adventureworks.com",
  "displayName": null,
  "type": null
}
```