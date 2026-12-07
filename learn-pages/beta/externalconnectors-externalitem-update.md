---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-07-14T00:39:00.0000000Z
git_commit_id: 05250b43e8accac48050e713384c286911cfb104
---

# Update externalItem - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.externalConnectors

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [externalitem](resources/externalconnectors-externalitem).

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

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| connection-id | string | The `id` property of the containing [externalConnection](resources/externalconnectors-externalconnection) |
| item-id | string | The developer-provided `id` property of the [externalItem](resources/externalconnectors-externalitem). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply the values for relevant fields that should be updated. Existing properties (excluding properties inside the `properties` object) that are not included in the request body will maintain their previous values or be recalculated based on changes to other property values. For best performance, don't include existing values that haven't changed. The following properties can be updated.

| Property | Type | Description |
| --- | --- | --- |
| acl | [microsoft.graph.externalConnectors.acl](resources/externalconnectors-acl) collection | An array of access control entries. Each entry specifies the access granted to a user or group. |
| content | [microsoft.graph.externalConnectors.externalItemContent](resources/externalconnectors-externalitemcontent) | A plain-text representation of the contents of the item. The text in this property is full-text indexed. |
| informationProtectionLabel | [microsoft.graph.externalConnectors.externalItemInformationProtectionLabel](resources/externalconnectors-externaliteminformationprotectionlabel) | Specifies the Microsoft Purview sensitivity label for the item. Set the **sensitivityLabelId** property to the GUID of a Purview sensitivity label. The service then applies the label rules to the item. To get the label GUID, use the [Get sensitivityLabel](sensitivitylabel-get) API or the [Get-Label](/en-us/powershell/module/exchangepowershell/get-label?view=exchange-ps) PowerShell command. Optional. |
| properties | Object | A property bag with the properties of the item. The properties MUST conform to the [schema](resources/externalconnectors-schema) defined for the [externalConnection](resources/externalconnectors-externalconnection). |

### Updating the acl collection

If the `acl` property is included in an update request, the existing ACL collection is overwritten with the collection included in the request.

### Updating the properties object

If the `properties` property is included in an update request, the existing property bag is overwritten with the value included in the request.

### Updating the informationProtectionLabel object

If the **informationProtectionLabel** property is included in an update request, the existing **informationProtectionLabel** bag is overwritten with the value in the request.

## Response

If successful, this method returns a `200 OK` response code and an updated [externalItem](resources/externalconnectors-externalitem) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/external/connections/contosohr/items/TSP228082938
Content-type: application/json

{
  "acl": [
    {
      "type": "everyone",
      "value": "67a141d8-cf4e-4528-ba07-bed21bfacd2d",
      "accessType": "grant",
    }
  ]
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "TSP228082938",
  "acl": [
    {
      "type": "everyone",
      "value": "67a141d8-cf4e-4528-ba07-bed21bfacd2d",
      "accessType": "grant",
    }
  ],
  "properties": {
    "title": "Error in the payment gateway",
    "priority": 1,
    "assignee": "john@contoso.com"
  },
  "content": {
    "value": "<h1>Error in payment gateway</h1><p>Error details...</p>",
    "type": "html"
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/externalconnectors-externalitem-update?view=graph-rest-1.0&accept=text/markdown)
