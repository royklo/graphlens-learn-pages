---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List teamworkTags - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of the [tag](resources/teamworktag) objects and their properties.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamworkTag.Read | TeamworkTag.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TeamworkTag.Read.All | TeamworkTag.ReadWrite.All |

## HTTP request

```http
GET /teams/{team-id}/tags
```

## Optional query parameters

This method supports the `$filter` and `$top`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [teamworkTag](resources/teamworktag) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/53c53217-fe77-4383-bc5a-ed4937a1aecd/tags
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
      "@odata.type": "#microsoft.graph.teamworkTag",
      "id": "MjQzMmI1N2ItMGFiZC00M2RiLWFhN2ItMTZlYWRkMTE1ZDM0IyM3ZDg4M2Q4Yi1hMTc5LTRkZDctOTNiMy1hOGQzZGUxYTIxMmUjI3RhY29VSjN2RGk==",
      "teamId": "53c53217-fe77-4383-bc5a-ed4937a1aecd",
      "displayName": "Finance",
      "description": "Finance Team for Mach 8 Project",
      "memberCount": 2,
      "tagType": "standard"
    },
    {
      "@odata.type": "#microsoft.graph.teamworkTag",
      "id": "MjQzMmI1N2ItMGFiZC00M2RiLWFhN2ItMTZlYWRkMTE1ZDM0IyNlYjY1M2Y5Mi04MzczLTRkZTYtYmZlYy01YjRkMjE2YjZhZGUjIzk3ZjYyMzQ0LTU3ZGMtNDA5Yy04OGFkLWM0YWYxNDE1OGZmNQ==",
      "teamId": "53c53217-fe77-4383-bc5a-ed4937a1aecd",
      "displayName": "Legal",
      "description": "Legal experts, ask us your legal questions",
      "memberCount": 4,
      "tagType": "standard"
    },
    {
      "@odata.type": "#microsoft.graph.teamworkTag",
      "id": "MjQzMmI1N2ItMGFiZC00M2RiLWFhN2ItMTZlYWRkMTE1ZDM0IyNlYjY1M2Y5Mi04MzczLTRkZTYtYmZlYy01YjRkMjE2YjZhZGUjIzk3ZjYyMzQ0LTU3ZGMtNDA5Yy04OGFkLWM0YWYxNDE1OGZmNQ==",
      "teamId": "53c53217-fe77-4383-bc5a-ed4937a1aecd",
      "displayName": "EveningShift",
      "description": null,
      "memberCount": 5,
      "tagType": "scheduled"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/teamworktag-list?view=graph-rest-beta&accept=text/markdown)
