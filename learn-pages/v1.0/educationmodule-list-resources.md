---
ms.date: 2024-06-21T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List module resources - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get all the [educationModuleResource](resources/educationmoduleresource) objects associated with a [module](resources/educationmodule). Only teachers, students, and applications with application permissions can perform this operation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EduCurricula.Read | EduCurricula.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EduCurricula.Read.All | EduCurricula.ReadWrite.All |

## HTTP request

```http
GET /education/classes/{id}/modules/{id}/resources
```

## Optional query parameters

This method supports the `$expand` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [educationModuleResource](resources/educationmoduleresource) objects in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/education/classes/37d99af7-cfc5-4e3b-8566-f7d40e4a2070/modules/ba8e4215-4fb2-4dba-abe7-a8f2585177d3/resources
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
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#education/classes('37d99af7-cfc5-4e3b-8566-f7d40e4a2070')/modules('ba8e4215-4fb2-4dba-abe7-a8f2585177d3')/resources",
    "@microsoft.graph.tips": "Use $select to choose only the properties your app needs, as this can lead to performance improvements. For example: GET education/classes('<guid>')/modules('<guid>')/resources?$select=resource",
    "value": [
        {
            "id": "6257a14b-4e09-4af0-b013-cbb468e64f8f",
            "resource": {
                "@odata.type": "#microsoft.graph.educationLinkResource",
                "displayName": "Where the Wonders of Learning Never Cease | Wonderopolis",
                "createdDateTime": "2023-06-23T14:39:27.2137354Z",
                "lastModifiedDateTime": "2023-06-23T14:39:27.213885Z",
                "link": "https://wonderopolis.org/",
                "createdBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                },
                "lastModifiedBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                }
            }
        },
        {
            "id": "445a73e6-a142-4681-87ff-beeff54cdce7",
            "resource": {
                "@odata.type": "#microsoft.graph.educationLinkResource",
                "displayName": "Where the Wonders of Learning Never Cease | Wonderopolis",
                "createdDateTime": "2023-06-23T14:40:41.0020471Z",
                "lastModifiedDateTime": "2023-06-23T14:40:41.002085Z",
                "link": "https://wonderopolis.org/",
                "createdBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                },
                "lastModifiedBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                }
            }
        },
        {
            "id": "a920a29d-1f5c-48d6-b647-85b91dc1dbaf",
            "resource": {
                "@odata.type": "#microsoft.graph.educationLinkResource",
                "displayName": "2023-06-24T17_13_22_819Z",
                "createdDateTime": "2023-06-23T17:49:09.475663Z",
                "lastModifiedDateTime": "2023-06-23T17:49:09.4756658Z",
                "link": "https://www.bing.com",
                "createdBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                },
                "lastModifiedBy": {
                    "application": null,
                    "device": null,
                    "user": {
                        "id": "cb1a4af3-0aba-4679-aa12-9f99bab0b61a",
                        "displayName": null
                    }
                }
            }
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/educationmodule-list-resources?view=graph-rest-beta&accept=text/markdown)
