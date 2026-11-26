---
ms.date: 2024-03-06T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Update listItem - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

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

Update the properties on a listItem.

```http
PATCH /sites/{site-id}/lists/{list-id}/items/{item-id}
```

Update column values on a listItem.

```http
PATCH /sites/{site-id}/lists/{list-id}/items/{item-id}/fields
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| *if-match* | `etag`. If this request header is included and the eTag provided doesn't match the current eTag on the item, a `412 Precondition Failed` response is returned and the item will not be updated. |

## Request body

In the request body, supply a JSON representation of a [fieldValueSet](resources/fieldvalueset) specifying the fields to update.

## Response

If successful, this method returns a `200 Ok` response code and a [fieldValueSet](resources/fieldvalueset) in the response body for the updated list item.

## Example

The following example updates the **Color** and **Quantity** fields of the list item with new values. All other values on the **listItem** are left alone.

### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/sites/{site-id}/lists/{list-id}/items/{item-id}/fields
Content-Type: application/json

{
    "Color": "Fuchsia",
    "Quantity": 934
}
```

---

### Response

```http
HTTP/1.1 200 Ok
Content-type: application/json

{
  "Name": "Widget",
  "Color": "Fuchsia",
  "Quantity": 934
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/listitem-update?view=graph-rest-beta&accept=text/markdown)
