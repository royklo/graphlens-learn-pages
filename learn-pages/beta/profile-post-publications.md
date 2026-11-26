---
ms.date: 2024-06-11T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Create publications - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Create a new [itemPublication](resources/itempublication) object in a user's [profile](resources/profile).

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
POST /me/profile/publications
POST /users/{id | userPrincipalName}/profile/publications
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [itemPublication](resources/itempublication) object.

The following table shows the properties that are possible to set when creating a new [itemPublication](resources/itempublication) object in a user's [profile](resources/profile).

| Property | Type | Description |
| --- | --- | --- |
| allowedAudiences | String | The audiences that are able to see the values contained within the entity. Inherited from [itemFacet](resources/itemfacet). The possible values are: `me`, `family`, `contacts`, `groupMembers`, `organization`, `federatedOrganizations`, `everyone`, `unknownFutureValue`. |
| createdBy | [identitySet](resources/identityset) | Provides the identifier of the user and/or application that created the entity. Inherited from [itemFacet](resources/itemfacet). |
| createdDateTime | DateTimeOffset | Provides the dateTimeOffset for when the entity was created. Inherited from [itemFacet](resources/itemfacet). |
| description | String | Description of the publication. |
| displayName | String | Title of the publication. |
| id | String | Identifier used for individually addressing the entity. Inherited from [entity](resources/entity) |
| inference | [inferenceData](resources/inferencedata) | Contains inference detail if the entity is inferred by the creating or modifying application. Inherited from [itemFacet](resources/itemfacet). |
| lastModifiedBy | [identitySet](resources/identityset) | Provides the identifier of the user and/or application that last modified the entity. Inherited from [itemFacet](resources/itemfacet). |
| lastModifiedDateTime | DateTimeOffset | Provides the dateTimeOffset for when the entity was created. Inherited from [itemFacet](resources/itemfacet). |
| publishedDate | Date | The date that the publication was published. |
| publisher | String | Publication or Publisher for the publication. |
| source | [personDataSource](resources/persondatasource) | Where the values originated if synced from another service. Inherited from [itemFacet](resources/itemfacet). |
| thumbnailUrl | String | URL referencing a thumbnail of the publication. |
| webUrl | String | URL referencing the publication. |

## Response

If successful, this method returns a `201 Created` response code and an [itemPublication](resources/itempublication) object in the response body.

## Examples

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/profile/publications
Content-Type: application/json

{
  "description": "One persons journey to the top of the branding management field.",
  "displayName": "Got Brands? The story of Innocenty Popov and his journey to the top.",
  "publishedDate": "Date",
  "publisher": "International Association of Branding Management Publishing",
  "thumbnailUrl": "https://iabm.io/sdhdfhsdhshsd.jpg",
  "webUrl": "https://www.iabm.io"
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
  "source": null,
  "description": "One persons journey to the top of the branding management field.",
  "displayName": "Got Brands? The story of Innocenty Popov and his journey to the top.",
  "publishedDate": "Date",
  "publisher": "International Association of Branding Management Publishing",
  "thumbnailUrl": "https://iabm.io/sdhdfhsdhshsd.jpg",
  "webUrl": "https://www.iabm.io"
}
```