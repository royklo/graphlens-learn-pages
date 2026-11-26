---
ms.date: 2026-07-22T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# List externalOriginResourceConnectors - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of [externalOriginResourceConnector](resources/externaloriginresourceconnector) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |

## HTTP request

```http
GET /identityGovernance/entitlementManagement/externalOriginResourceConnectors
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [externalOriginResourceConnector](resources/externaloriginresourceconnector) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/v1.0/identityGovernance/entitlementManagement/externalOriginResourceConnectors
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.externalOriginResourceConnector",
      "id": "e363ebb8-6faa-4980-ac5b-eefc196e1cd4",
      "displayName": "SAP IAG Connector",
      "description": "SAP IAG Connector description",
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
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/entitlementmanagement-list-externaloriginresourceconnectors?view=graph-rest-beta&accept=text/markdown)
