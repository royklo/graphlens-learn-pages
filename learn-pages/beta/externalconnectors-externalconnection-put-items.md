---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-07-24T00:34:00.0000000Z
git_commit_id: cf7f58e8bd080906a01d33fa6371fec221799629
---

# Create externalItem - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.externalConnectors

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [externalItem](resources/externalconnectors-externalitem).

This API can be used to create a custom item. The containing [externalConnection](resources/externalconnectors-externalconnection) must have a [schema](resources/externalconnectors-schema) registered of the corresponding type.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ExternalItem.ReadWrite.OwnedBy | ExternalItem.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ExternalItem.ReadWrite.OwnedBy | ExternalItem.ReadWrite.All |

## HTTP request

```http
PUT /external/connections/{connection-id}/items/{item-id}
```

**Path parameters**

| Parameter | Type | Description |
| --- | --- | --- |
| connection-id | string | The `id` property of the containing [externalConnection](resources/externalconnectors-externalconnection) |
| item-id | string | The developer-provided `id` property of the [externalItem](resources/externalconnectors-externalitem). If no item already exists with this `id`, a new item is created. If an item already exists with this `id`, it's overwritten by the object sent in the body. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of an [externalItem](resources/externalconnectors-externalitem) object. The payload is limited to 30 MB.

When you create an **externalItem**, the following properties are required: **acl** and **properties**. The **properties** object must contain at least one property. You can also use the **informationProtectionLabel** property to set a Microsoft Purview sensitivity label on an **externalItem**.

All `DateTime` type properties must be in ISO 8601 format.

Properties on an `externalItem` should use type specifiers in the payload in the following scenarios:

- For `String` type properties, if the value contains non-ASCII characters.

    ```json
    "description@odata.type": "String",
    "description": "Kandierte Äpfel"
    ```
- For all collection types.

    ```json
    "categories@odata.type": "Collection(String)"
    "categories": [
      "red",
      "blue"
    ]
    ```

    Important

    When including a property of type `Collection(DateTime)`, you must use the type specifier `Collection(DateTimeOffset)`.

## Response

If successful, this method returns `200 OK` response code.

## Examples

### Example: Create a custom item

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/external/connections/contosohr/items/TSP228082938
Content-type: application/json

{
  "acl": [
    {
      "type": "user",
      "value": "e811976d-83df-4cbd-8b9b-5215b18aa874",
      "accessType": "grant",
      "identitySource": "azureActiveDirectory"
    },
    {
      "type": "group",
      "value": "14m1b9c38qe647f6a",
      "accessType": "deny",
      "identitySource": "external"
    }
  ],
  "properties": {
    "title": "Fix issues with Payment gateway",
    "priority": 1,
    "assignee": "john@contoso.com"
  },
  "content": {
    "value": "Payment gateway module has the following tasks to be completed...",
    "type": "text"
  },
  "informationProtectionLabel": { 
    "sensitivityLabelId": "b6a62c3c-d471-4a3e-9f5f-93c1f928b02d"
  } 
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/externalconnectors-externalconnection-put-items?view=graph-rest-1.0&accept=text/markdown)
