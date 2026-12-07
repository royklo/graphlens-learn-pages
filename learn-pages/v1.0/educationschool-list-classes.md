---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-05-14T00:20:00.0000000Z
git_commit_id: ebcc90c614c965aed201b7442bf7cc9bec8571cf
---

# List classes of an educationSchool - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get the [educationClass](resources/educationclass) resources owned by an [educationSchool](resources/educationschool).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EduRoster.ReadBasic | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EduRoster.Read.All | EduRoster.ReadWrite.All |

## HTTP request

```http
GET /education/schools/{educationSchoolId}/classes
```

## Optional query parameters

You can use the OData query option `$orderby` to sort groups in an organization by the **displayName** values, as shown in the following example:

```http
GET https://graph.microsoft.com/v1.0/groups?$orderby=displayName
```

You can also use the `$filter`, `$count` and `$search` query parameters to limit the response.

When items are added or updated for this resource, they are specially indexed for use with the `$count` and `$search` query parameters. There can be a slight delay between when an item is added or updated and when it is available in the index.

For more information on OData query options, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [educationClass](resources/educationclass) objects in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/education/schools/f2598f43-629c-4ea9-9265-97a34839644e/classes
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
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#Collection(microsoft.graph.educationClass)",
    "value": [
        {
            "id": "733b514d-790b-4542-9efd-1558644d8b1e",
            "description": "Negotiation For Beginners training",
            "displayName": "Negotiation For Beginners",
            "mailNickname": "NegotiationForBeginners"
        },
        {
            "id": "be29b3cb-f58e-4c83-9f58-ed082c317c2d",
            "description": "Advanced Presentation Skills training",
            "displayName": "Advanced Presentation Skills",
            "mailNickname": "AdvancedPresentationSkills"
        },
        {
            "id": "ef18b112-d6dc-4b56-8cee-85f82dbe8a7d",
            "description": "Presentation Skills 101 training",
            "displayName": "Presentation Skills 101",
            "mailNickname": "PresentationSkills101"
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/educationschool-list-classes?view=graph-rest-beta&accept=text/markdown)
