---
ms.date: 2024-08-19T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 81b33d22bd6e0c616e8aa07481b40f9c07f94e20
---

# List provisioningPolicies - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List properties and relationships of the [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) objects.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/provisioningPolicies
```

## Optional query parameters

This method supports `$select`, `$filter`, and `$expand` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/provisioningPolicies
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
      "@odata.type": "#microsoft.graph.cloudPcProvisioningPolicy",
      "description": "Description value",
      "displayName": "Display Name value",
      "domainJoinConfigurations": [
        {
          "onPremisesConnectionId": "16ee6c71-fc10-438b-88ac-daa1ccafffff",
          "type": "hybridAzureADJoin"
        },
        {
          "onPremisesConnectionId": "26e16c71-f210-438b-88ac-d481ccafffff",
          "type": "hybridAzureADJoin"
        }
      ],
      "microsoftManagedDesktop": {
          "managedType": "starterManaged",
          "profile": null
      },
      "autopatch": {
          "autopatchGroupId": "91197a0b-3a74-408d-ba88-bce3fdc4e5eb"
      },
      "autopilotConfiguration": {
          "devicePreparationProfileId": "59e5d3d2-ec68-4bfe-9693-27975b318990",
          "applicationTimeoutInMinutes": 60,
          "onFailureDeviceAccessDenied": false
      },
      "enableSingleSignOn": true,
      "id": "1d164206-bf41-4fd2-8424-a3192d39ffff",
      "imageDisplayName": "Image Display Name value",
      "imageId": "Image ID value",
      "imageType":"custom",
      "windowsSetting": {
          "locale": "en-US"
      },
      "managedBy": "windows365",
      "provisioningType": "dedicated",
      "userSettingsPersistenceConfiguration": {
          "userSettingsPersistenceEnabled": true,
          "userSettingsPersistenceStorageSizeCategory": "fourGB"
      },
      "snapshotResetMode": "notApplicable"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-list-provisioningpolicies?view=graph-rest-1.0&accept=text/markdown)
