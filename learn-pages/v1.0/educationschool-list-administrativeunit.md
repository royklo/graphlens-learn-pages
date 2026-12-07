---
ms.date: 2024-03-06T00:00:00.0000000Z
updated_at: 2024-12-10T05:32:00.0000000Z
git_commit_id: c1bc6f8d93f23ee05987f6d7e73c0fd81828d65e
---

# List administrativeUnit an educationSchool - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of **administrativeUnits** associated with an [educationSchool](resources/educationschool) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EduRoster.ReadBasic | Directory.Read.All, EduRoster.Read, EduRoster.Write |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EduRoster.Read.All | Directory.Read.All, EduRoster.ReadWrite.All |

## HTTP request

```http
GET /education/schools/{educationSchoolId}/administrativeUnit
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [administrativeUnit](resources/administrativeunit) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/education/classes/{educationClassId}/members/{educationUserId}/schools/{educationSchoolId}/administrativeUnit
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.administrativeUnit",
      "id": "03e281d6-81d6-03e2-d681-e203d681e203",
      "deletedDateTime": "String (timestamp)",
      "displayName": "String",
      "description": "String",
      "visibility": "String"
    }
  ]
}
```