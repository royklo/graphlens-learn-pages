---
ms.date: 2025-08-27T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# Create educationGradingScheme - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [educationGradingScheme](resources/educationgradingscheme) on an [educationClass](resources/educationclass). Only teachers can perform this operation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EduAssignments.ReadWriteBasic | EduAssignments.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /education/classes/{id}/assignmentSettings/gradingSchemes
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json |

## Request body

In the request body, supply a JSON representation of an [educationGradingScheme](resources/educationgradingscheme) object.

## Response

If successful, this method returns a `201 Created` response code and an [educationGradingScheme](resources/educationgradingscheme) object in the response body.

## Examples

### Request

The following example shows the request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/education/classes/de45722a-c202-43a9-9dd5-d82c45bcef91/assignmentSettings/gradingSchemes
Content-Type: application/json
 
{
  "displayName": "PassFailScheme",
  "grades": [
    {
      "displayName": "Pass",
      "minPercentage": 70,
      "defaultPercentage": 90
    },
    {
      "displayName": "Fail",
      "minPercentage": 0,
      "defaultPercentage": 50
    }
  ]
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#education/classes('de45722a-c202-43a9-9dd5-d82c45bcef91')/assignmentSettings/gradingSchemes/$entity",
  "id": "acdbd23c-004e-4965-8e57-fa08c7d2020d",
  "displayName": "PassFailScheme",
  "hidePointsDuringGrading": false,
  "grades": [
    {
      "displayName": "Pass",
      "minPercentage": 70,
      "defaultPercentage": 90
    },
    {
      "displayName": "Fail",
      "minPercentage": 0,
      "defaultPercentage": 50
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/educationassignmentsettings-post-gradingschemes?view=graph-rest-1.0&accept=text/markdown)
