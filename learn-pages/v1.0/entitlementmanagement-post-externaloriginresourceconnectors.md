---
ms.date: 2026-07-22T00:00:00.0000000Z
updated_at: 2026-11-14T00:48:00.0000000Z
git_commit_id: a8997dcb7b38b925b58b06076cd8f7f17947488a
---

# Create externalOriginResourceConnector - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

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

For an SAP Access Control (SAP AC) connector, set **connectorType** to `sapAc` and supply [externalSapAcConnectionInfo](resources/externalsapacconnectioninfo) for **connectionInfo**. Specify `#microsoft.graph.clientCredentialAuthenticationInfo` as the `@odata.type` of its nested **authenticationInfo** object. Credential references remain subject to the originating system's access requirements.

| Property | Type | Description |
| --- | --- | --- |
| connectionInfo | [connectionInfo](resources/connectioninfo) | The connection information for the external origin resource connector. Required. |
| connectorType | connectorType | The type of connector. The possible values are: `sapIag`, `sapAc`, `unknownFutureValue`. Required. |
| description | String | The description of the external origin resource connector. Required. |
| displayName | String | The display name of the external origin resource connector. Required. |

## Response

If successful, this method returns a `201 Created` response code and an [externalOriginResourceConnector](resources/externaloriginresourceconnector) object in the response body.

## Examples

### Example 1: Create an SAP IAG connector

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/identityGovernance/entitlementManagement/externalOriginResourceConnectors
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "displayName": "SAP IAG Connector",
  "description": "This connector helps integrate Microsoft Entra with SAP IAG",
  "connectorType": "sapIag",
  "connectionInfo": {
    "@odata.type": "microsoft.graph.externalTokenBasedSapIagConnectionInfo",
    "url": "https://contoso.example.com",
    "accessTokenUrl": "https://contoso.example.com/oauth/token",
    "clientId": "e9ad8b1d-959c-4e86-8ba2-2cbf4d14bc29",
    "keyVaultName": "Keyvault",
    "secretName": "clientSecret",
    "subscriptionId": "5ee98b73-d9df-43a7-8a92-36855054bdee",
    "resourceGroup": "SAP IAG Group"
  }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "id": "ea32a820-9c92-428d-ba21-a33b0c00cfb2",
  "displayName": "SAP IAG Connector",
  "description": "This connector helps integrate Microsoft Entra with SAP IAG",
  "connectorType": "sapIag",
  "connectionInfo": {
    "@odata.type": "microsoft.graph.externalTokenBasedSapIagConnectionInfo",
    "url": "https://contoso.example.com",
    "accessTokenUrl": "https://contoso.example.com/oauth/token",
    "clientId": "e9ad8b1d-959c-4e86-8ba2-2cbf4d14bc29",
    "keyVaultName": "Keyvault",
    "secretName": "clientSecret",
    "subscriptionId": "5ee98b73-d9df-43a7-8a92-36855054bdee",
    "resourceGroup": "SAP IAG Group"
  },
  "createdBy": "admin@contoso.com",
  "createdDateTime": "2026-02-23T10:15:30Z",
  "modifiedBy": null,
  "modifiedDateTime": null
}
```

### Example 2: Create an SAP AC connector

The following example illustrates the connection and authentication settings for an SAP AC connector.

#### Request

```http
POST https://graph.microsoft.com/v1.0/identityGovernance/entitlementManagement/externalOriginResourceConnectors
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "displayName": "SAP AC connector",
  "description": "Access governance for the SAP AC system",
  "connectorType": "sapAc",
  "connectionInfo": {
    "@odata.type": "#microsoft.graph.externalSapAcConnectionInfo",
    "url": "https://sap-ac.contoso.com/http/",
    "subscriptionId": "11111111-1111-4111-8111-111111111111",
    "resourceGroup": "sap-ac-governance",
    "keyVaultName": "contoso-sap-ac",
    "systemId": "AC1CLNT100",
    "userIdentifier": "email",
    "authenticationInfo": {
      "@odata.type": "#microsoft.graph.clientCredentialAuthenticationInfo",
      "clientId": "33333333-3333-4333-8333-333333333333",
      "secretName": "sap-ac-client-secret",
      "accessTokenUrl": "https://sap-ac-auth.contoso.com/oauth/token"
    }
  }
}
```

#### Response

The following example shows a shortened response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
  "id": "22222222-2222-4222-8222-222222222222",
  "displayName": "SAP AC connector",
  "description": "Access governance for the SAP AC system",
  "connectorType": "sapAc",
  "connectionInfo": {
    "@odata.type": "#microsoft.graph.externalSapAcConnectionInfo",
    "url": "https://sap-ac.contoso.com/http/",
    "subscriptionId": "11111111-1111-4111-8111-111111111111",
    "resourceGroup": "sap-ac-governance",
    "keyVaultName": "contoso-sap-ac",
    "systemId": "AC1CLNT100",
    "userIdentifier": "email",
    "authenticationInfo": {
      "@odata.type": "#microsoft.graph.clientCredentialAuthenticationInfo",
      "clientId": "33333333-3333-4333-8333-333333333333",
      "secretName": "sap-ac-client-secret",
      "accessTokenUrl": "https://sap-ac-auth.contoso.com/oauth/token"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/entitlementmanagement-post-externaloriginresourceconnectors?view=graph-rest-beta&accept=text/markdown)
