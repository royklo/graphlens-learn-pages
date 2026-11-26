---
ms.date: 2024-06-10T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Create certifications - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Create a new [personCertification](resources/personcertification) object in a user's [profile](resources/profile).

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
POST /me/profile/certifications
POST /users/{id | userPrincipalName}/profile/certifications
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [personCertification](resources/personcertification) object.

The following table shows the properties that are possible to set when creating a new [personCertification](resources/personcertification) object in a user's [profile](resources/profile).

| Property | Type | Description |
| --- | --- | --- |
| allowedAudiences | String | The audiences that are able to see the values contained within the entity. Inherited from [itemFacet](resources/itemfacet). The possible values are: `me`, `family`, `contacts`, `groupMembers`, `organization`, `federatedOrganizations`, `everyone`, `unknownFutureValue`. |
| certificationId | String | The referenceable identifier for the certification. |
| description | String | Description of the certification. |
| displayName | String | Title of the certification. |
| endDate | Date | The date that the certification expires. |
| inference | [inferenceData](resources/inferencedata) | Contains inference detail if the entity is inferred by the creating or modifying application. Inherited from [itemFacet](resources/itemfacet). |
| issuedDate | Date | The date that the certification was issued. |
| issuingAuthority | String | Authority which granted the certification. |
| issuingCompany | String | Authority which granted the certification. |
| source | [personDataSource](resources/persondatasource) | Where the values originated if synced from another service. Inherited from [itemFacet](resources/itemfacet). |
| startDate | Date | The date that the certification became valid. |
| thumbnailUrl | String | URL referencing a thumbnail of the certification. |
| webUrl | String | URL referencing the certification. |

## Response

If successful, this method returns a `201 Created` response code and an [personCertification](resources/personcertification) object in the response body.

## Examples

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/me/profile/certifications
Content-Type: application/json

{
  "certificationId": "KB-1235466333663322",
  "description": "Blackbelt in Marketing - Brand Management",
  "displayName": "Marketing Blackbelt - Brand Management",
  "thumbnailUrl": "https://iame.io/dfhdfdfd334.jpg",
  "webUrl": "https://www.iame.io/blackbelt"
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
  "certificationId": "KB-1235466333663322",
  "description": "Blackbelt in Marketing - Brand Management",
  "displayName": "Marketing Blackbelt - Brand Management",
  "endDate": "Date",
  "issuedDate": "Date",
  "issuingAuthority": null,
  "issuingCompany": null,
  "startDate": "Date",
  "thumbnailUrl": "https://iame.io/dfhdfdfd334.jpg",
  "webUrl": "https://www.iame.io/blackbelt"
}
```