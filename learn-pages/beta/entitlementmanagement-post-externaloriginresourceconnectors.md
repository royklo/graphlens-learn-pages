---
ms.date: 2026-02-23T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 1004c585a265af862e0af427ed0ef48b5638523c
---

# Create externalOriginResourceConnector - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Creates a new [externalOriginResourceConnector](resources/externaloriginresourceconnector) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.ReadWrite.All | Not available. |

## HTTP request

```http
POST /identityGovernance/entitlementManagement/externalOriginResourceConnectors
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [externalOriginResourceConnector](resources/externaloriginresourceconnector) object.

You can specify the following properties when creating an **externalOriginResourceConnector**.

| Property | Type | Description |
| --- | --- | --- |
| connectionInfo | [connectionInfo](resources/connectioninfo) | The connection information for the external origin resource connector. Required. |
| connectorType | connectorType | The type of connector. The possible values are: `sapIag`, `sapAc`, `unknownFutureValue`. Required. |
| description | String | The description of the external origin resource connector. Required. |
| displayName | String | The display name of the external origin resource connector. Required. |

## Response

If successful, this method returns a `201 Created` response code and an [externalOriginResourceConnector](resources/externaloriginresourceconnector) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/externalOriginResourceConnectors
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "displayName": "SAP Access Control",
  "description": "SAP Access Control connector",
  "connectorType": "sapAc",
  "connectionInfo": {
    "@odata.type": "microsoft.graph.externalTokenBasedSapIagConnectionInfo",
    "url": "dev.test",
    "accessTokenUrl": "9e90019f-6256-41fa-a225-5ef9cc1d9bf8",
    "clientId": "e9ad8b1d-959c-4e86-8ba2-2cbf4d14bc29",
    "keyVaultName": "Keyvault",
    "secretName": "Test",
    "subscriptionId": "5ee98b73-d9df-43a7-8a92-36855054bdee",
    "resourceGroup": "SAPIAG Group"
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "id": "375db7fb-280f-5d24-1abd-c63e0311c131",
  "displayName": "SAP Access Control",
  "description": "SAP Access Control connector",
  "connectorType": "sapAc",
  "connectionInfo": {
    "@odata.type": "microsoft.graph.externalTokenBasedSapIagConnectionInfo",
    "url": "dev.test",
    "accessTokenUrl": "9e90019f-6256-41fa-a225-5ef9cc1d9bf8",
    "clientId": "e9ad8b1d-959c-4e86-8ba2-2cbf4d14bc29",
    "keyVaultName": "Keyvault",
    "secretName": "Test",
    "subscriptionId": "5ee98b73-d9df-43a7-8a92-36855054bdee",
    "resourceGroup": "SAPIAG Group"
  },
  "createdBy": "admin@contoso.com",
  "createdDateTime": "2026-02-23T10:15:30Z",
  "modifiedBy": "admin@contoso.com",
  "modifiedDateTime": "2026-02-23T10:15:30Z"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/entitlementmanagement-post-externaloriginresourceconnectors?view=graph-rest-1.0&accept=text/markdown)
