---
ms.date: 2024-06-10T00:00:00.0000000Z
updated_at: 2024-11-21T04:12:00.0000000Z
git_commit_id: f9dbaea03a27cfbfcbddd096fa01d2578480e1cc
---

# Create verticalSection - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Create a [verticalSection](resources/verticalsection) object in a given [sitePage](resources/sitepage).

A [sitePage](resources/sitepage) can only have one vertical section. If a vertical section already exists, this method returns a `409 Conflict` response code.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.ReadWrite.All | Not available. |

## HTTP request

```http
PUT /sites/{site-id}/pages/{page-id}/microsoft.graph.sitePage/canvasLayout/verticalSection
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [verticalSection](resources/verticalsection) resource to create.

## Response

If successful, this method returns a `201 Created` response code and a created [verticalSection](resources/verticalsection) object in the response body.

If the vertical section already exists, this method returns a `409 Conflict` response code.

## Examples

### Request

The following is an example of a request.

```http
PUT https://graph.microsoft.com/v1.0/sites/7f50f45e-714a-4264-9c59-3bf43ea4db8f/pages/df69e386-6c58-4df2-afc0-ab6327d5b202/microsoft.graph.sitePage/canvasLayout/verticalSection
Content-Type: application/json

{
  "emphasis": "soft",
  "webparts":[
    {
      "id":"20a69b85-529c-41f3-850e-c93458aa74eb",
      "innerHtml":"<p>sample text in text web part</p>"
    }
  ]
}
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "emphasis": "soft",
  "webparts":[
    {
      "id":"20a69b85-529c-41f3-850e-c93458aa74eb",
      "innerHtml":"<p>sample text in text web part</p>"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/sitepage-post-verticalsection?view=graph-rest-beta&accept=text/markdown)
