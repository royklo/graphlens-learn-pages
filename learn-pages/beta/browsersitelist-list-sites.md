---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List browserSites - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [browserSite](resources/browsersite) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BrowserSiteLists.Read.All | BrowserSiteLists.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BrowserSiteLists.Read.All | BrowserSiteLists.ReadWrite.All |

## HTTP request

```http
GET /admin/edge/internetExplorerMode/siteLists/{browserSiteListId}/sites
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

If successful, this method returns a `200 OK` response code and a collection of [browserSite](resources/browsersite) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/edge/internetExplorerMode/siteLists/e370d818-f650-5ab1-499e-5915e83f4573/sites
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
            "status": "pendingEdit",
            "id": "a22cbc85-d5d2-4e61-8414-42e6704c36f7",
            "webUrl": "www.microsoft.com",
            "targetEnvironment": "microsoftEdge",
            "mergeType": "default",
            "compatibilityMode": "default",
            "allowRedirect": false,
            "comment": "Updating to Edge.",
            "lastModifiedDateTime": "2022-06-29T15:44:27.2154899Z",
            "createdDateTime": "2022-06-29T14:51:23.8662595Z",
            "deletedDateTime": null,
            "lastModifiedBy": {
                "user": {
                    "id": "f6ff107e-bc40-4918-a432-8d7b60030a7c",
                    "displayName": "Joe Smith"
                },
                "application": null
            },
            "history": [
                {
                    "publishedDateTime": "2022-06-29T14:51:23.8662592Z",
                    "allowRedirect": true,
                    "comment": "A site that opens in InternetExplorer11",
                    "compatibilityMode": "default",
                    "targetEnvironment": "internetExplorer11",
                    "mergeType": "default",
                    "lastModifiedBy": {
                        "user": {
                            "id": "f6ff107e-bc40-4918-a432-8d7b60030a7c",
                            "displayName": "Joe Smith"
                        },
                        "application": null
                    }
                }
            ]
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/browsersitelist-list-sites?view=graph-rest-1.0&accept=text/markdown)
