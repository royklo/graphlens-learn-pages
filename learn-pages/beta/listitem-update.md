---
ms.date: 2017-09-11T00:00:00.0000000Z
updated_at: 2026-08-28T20:30:00.0000000Z
git_commit_id: 4a9839ac5cd1094741ce81ff85b00321fbe31f50
---

# Update a record in a SharePoint list - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties on a **[listItem](resources/listitem)**.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /sites/{site-id}/lists/{list-id}/items/{item-id}/fields
```

## Optional request headers

| Name | Value | Description |
| --- | --- | --- |
| *if-match* | etag | If this request header is included and the eTag provided doesn't match the current eTag on the item, a `412 Precondition Failed` response is returned and the item will not be updated. |

## Request body

In the request body, supply a JSON representation of a [fieldValueSet](resources/fieldvalueset) specifying the fields to update.

## Example

The following example shows a request that updates the Color and Quantity fields of the list item with new values. All other values on the listItem are left alone.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/sites/{site-id}/lists/{list-id}/items/{item-id}/fields
Content-Type: application/json

{
    "Color": "Fuchsia",
    "Quantity": 934
}
```

---

## Response

If successful, this method returns a [fieldValueSet](resources/fieldvalueset) in the response body for the updated list item.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "Name": "Widget",
  "Color": "Fuchsia",
  "Quantity": 934
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/listitem-update?view=graph-rest-1.0&accept=text/markdown)
