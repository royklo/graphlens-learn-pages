---
ms.date: 2024-10-30T00:00:00.0000000Z
updated_at: 2026-06-06T00:39:00.0000000Z
git_commit_id: 079340ab74ca3ef01af41b529b67f9840cfdf402
---

# Delete pageTemplate - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [pageTemplate](resources/pagetemplate) from the templates folder in a [site](resources/site).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.ReadWrite.All | Not available. |

## HTTP request

```http
DELETE /sites/{site-id}/pageTemplates/{pageTemplate-id}/microsoft.graph.pageTemplate
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token} Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| *if-match* | etag. If this request header is included and the eTag provided doesn't match the current tag on the item, a `412 Precondition Failed` response is returned and the item isn't deleted. |

## Request body

Don't supply a request body with this method.

## Response

If successful, this method returns a `204 No Content` HTTP response. It doesn't return anything in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/sites/dd00d52e-0db7-4d5f-8269-90060ac688d1/pageTemplates/7bf14f9b-8764-4e54-bc5a-ee7d83dd09f7/microsoft.graph.pageTemplate
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```