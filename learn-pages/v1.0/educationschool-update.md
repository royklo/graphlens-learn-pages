---
ms.date: 2024-06-25T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update educationSchool - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of an [educationSchool](resources/educationschool) object.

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
| Application | EduRoster.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /education/schools/{id}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json |

## Request body

In the request body, supply a JSON representation of the [educationSchool](resources/educationschool) object.

The following table shows the properties that are required when you update the [educationSchool](resources/educationschool).

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Display name of the school. Inherited from [educationOrganization](resources/educationorganization). |
| description | String | Description of the school. Inherited from [educationOrganization](resources/educationorganization). |
| externalSource | educationExternalSource | Source where this organization was created from. Inherited from [educationOrganization](resources/educationorganization). The possible values are: `sis`, `manual`. |
| externalSourceDetail | String | The name of the external source this resources was generated from. |
| principalEmail | String | Email address of the principal. |
| principalName | String | Name of the principal. |
| externalPrincipalId | String | ID of principal in syncing system. |
| highestGrade | String | Highest grade taught. |
| lowestGrade | String | Lowest grade taught. |
| schoolNumber | String | School Number. |
| externalId | String | ID of school in syncing system. |
| phone | String | Phone number of school. |
| fax | String | Fax number of school. |
| createdBy | [identitySet](resources/identityset) | Entity who created the school. |
| address | [physicalAddress](resources/physicaladdress) | Address of the school. |

## Response

If successful, this method returns a `200 OK` response code and an updated [educationSchool](resources/educationschool) object in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/education/schools/{school-id}
Content-type: application/json

{
  "displayName": "Fabrikam Arts High School",
  "description": "Magnate school for the arts. Los Angeles School District"
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "10002",
  "displayName": "Fabrikam Arts High School",
  "description": "Magnate school for the arts. Los Angeles School District",
  "status": "String",
  "externalSource": "String",
  "principalEmail": "AmyR@fabrikam.com",
  "principalName": "Amy Roebuck",
  "externalPrincipalId": "14007",
  "highestGrade": "12",
  "lowestGrade": "9",
  "schoolNumber": "10002",
  "address": {
    "city": "Los Angeles",
    "countryOrRegion": "United States",
    "postalCode": "98055",
    "state": "CA",
    "street": "12345 Main St."
  },
  "externalId": "10002",
  "phone": "+1 (253) 555-0102"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/educationschool-update?view=graph-rest-beta&accept=text/markdown)
