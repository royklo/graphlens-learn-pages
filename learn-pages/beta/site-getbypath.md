---
ms.date: 2017-09-10T00:00:00.0000000Z
updated_at: 2026-05-06T00:32:00.0000000Z
git_commit_id: 6ce30b222f4d381cfa9e7d3cf6cea4429ef0de78
---

# Get SharePoint site by path - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve properties and relationships for a [site](resources/site) resource. A **site** resource represents a team site in SharePoint.

In addition to retrieving a [site by ID](site-get) you can retrieve a site based on server-relative URL path.

- Site collection hostname (contoso.sharepoint.com)
- Site path, relative to server hostname.

There is also a reserved site identifier, `root`, which always references the root site for a given target, as follows:

- `/sites/root`: The tenant root site.
- `/groups/{group-id}/sites/root`: The group's team site.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.Read.All | Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.Read.All | Sites.ReadWrite.All |

## HTTP Request

To access the root SharePoint site with a relative path:

```http
GET /sites/{hostname}:/{relative-path}
```

## Response

This method returns a [site](resources/site) resource for the site referenced by the unique identifier.

```http
HTTP/1.1 200 OK

{
  "id": "contoso.sharepoint.com,2C712604-1370-44E7-A1F5-426573FDA80A,2D2244C3-251A-49EA-93A8-39E1C3A060FE",
  "owner": {
    "user": {
      "displayName": "Daron Spektor",
      "id": "5280E7FE-DC7A-4486-9490-E790D81DFEB3"
    }
  },
  "displayName": "OneDrive Team Site",
  "name": "1drvteam",
  "createdDateTime": "2017-05-09T20:56:00Z",
  "lastModifiedDateTime": "2017-05-09T20:56:01Z",
  "webUrl": "https://contoso.sharepoint.com/teams/1drvteam"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/site-getbypath?view=graph-rest-1.0&accept=text/markdown)
