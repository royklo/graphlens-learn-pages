---
ms.date: 2024-06-21T00:00:00.0000000Z
updated_at: 2026-05-14T00:20:00.0000000Z
git_commit_id: ebcc90c614c965aed201b7442bf7cc9bec8571cf
---

# Update page - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the content of a OneNote page.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Notes.ReadWrite | Notes.ReadWrite.All |
| Delegated (personal Microsoft account) | Notes.ReadWrite | Not available. |
| Application | Notes.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /me/onenote/pages/{id}/content
PATCH /users/{id | userPrincipalName}/onenote/pages/{id}/content
PATCH /groups/{id}/onenote/pages/{id}/content
PATCH /sites/{id}/onenote/pages/{id}/content
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | string | `application/json` |

## Request body

In the request body, supply an array of [patchContentCommand](resources/patchcontentcommand) objects that represent the changes to the page. For more information and examples, see [Update OneNote pages](/en-us/graph/onenote-update-page).

## Response

If successful, this method returns a `204 No Content` response code. No JSON data is returned for a PATCH request.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/me/onenote/pages/{id}/content
Content-type: application/json

[
   {
    'target':'#para-id',
    'action':'insert',
    'position':'before',
    'content':'<img src="image-url-or-part-name" alt="image-alt-text" />'
  }, 
  {
    'target':'#list-id',
    'action':'append',
    'content':'<li>new-page-content</li>'
  }
]
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/page-update?view=graph-rest-beta&accept=text/markdown)
