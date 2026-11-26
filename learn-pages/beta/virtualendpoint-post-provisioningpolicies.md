---
ms.date: 2024-08-19T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 81b33d22bd6e0c616e8aa07481b40f9c07f94e20
---

# Create cloudPcProvisioningPolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/provisioningPolicies
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) object.

The following table lists the properties that you can include when you create the [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy).

| Property | Type | Description |
| --- | --- | --- |
| description | String | The provisioning policy description. Optional. |
| displayName | String | The display name for the provisioning policy. Required. |
| domainJoinConfigurations | [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) collection | Specifies a list ordered by priority on how Cloud PCs join Microsoft Entra ID. Required. |
| imageDisplayName | String | The display name for the OS image you're provisioning. Optional. |
| imageId | String | Required. The ID of the operating system image you want to provision on Cloud PCs. The format for a gallery type image is: {publisher\_offer\_sku}. Supported values for each of the parameters are as follows:<br>- publisher: `Microsoftwindowsdesktop`.<br>- offer: `windows-ent-cpc`.<br>- sku: `21h1-ent-cpc-m365`, `21h1-ent-cpc-os`, `20h2-ent-cpc-m365`, `20h2-ent-cpc-os`, `20h1-ent-cpc-m365`, `20h1-ent-cpc-os`, `19h2-ent-cpc-m365` and `19h2-ent-cpc-os`. |
| imageType | cloudPcProvisioningPolicyImageType | The type of OS image (custom or gallery) you want to provision on Cloud PCs. The possible values are: `gallery`, `custom`. Required. |
| provisioningType | [cloudPcProvisioningType](resources/cloudpcprovisioningpolicy#cloudpcprovisioningtype-values) | Specifies the type of license used when provisioning Cloud PCs using this policy. By default, the license type is `dedicated` if the **provisioningType** isn't specified when you create the **cloudPcProvisioningPolicy**. You can't change this property after the **cloudPcProvisioningPolicy** was created. The possible values are: `dedicated`, `shared`, `unknownFutureValue`, `sharedByUser`, `sharedByEntraGroup`. Use the `Prefer: include-unknown-enum-members` request header to get the following values from this [evolvable enum](/en-us/graph/best-practices-concept#handling-future-members-in-evolvable-enumerations): `sharedByUser`, `sharedByEntraGroup`. The `shared` member is deprecated and will stop returning on April 30, 2027; going forward, use the `sharedByUser` member. Optional. |
| snapshotResetMode | [cloudPcSnapshotResetMode](resources/cloudpcprovisioningpolicy#cloudpcsnapshotresetmode-values) | Indicates whether snapshot reset is available for this provisioning policy. The possible values are: `notApplicable`, `enabled`, `disabled`, `unknownFutureValue`. The default value is `notApplicable`. Optional. |
| userSettingsPersistenceConfiguration | [cloudPcUserSettingsPersistenceConfiguration](resources/cloudpcusersettingspersistenceconfiguration) | Indicates specific settings that enable the persistence of user application settings between Cloud PC sessions. The default value is `null`. This feature is only available for Cloud PC provisioning policies of type `sharedByEntraGroup`. Supports `$select`. Optional. |
| windowsSetting | [cloudPcWindowsSettings](resources/cloudpcwindowssetting) | Indicates a specific Windows setting to configure during the creation of Cloud PCs for this provisioning policy. Supports `$select`. Optional. |
| domainJoinConfiguration (deprecated) | [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) | Specifies how Cloud PCs join Microsoft Entra ID. The **domainJoinConfiguration** property is deprecated and will stop returning data on May 31, 2024. Going forward, use the **domainJoinConfigurations** property. |
| onPremisesConnectionId (deprecated) | String | The ID of the cloudPcOnPremisesConnection. To ensure that Cloud PCs have network connectivity and that they domain join, choose a connection with a virtual network that the Cloud PC service validated it. The **onPremisesConnectionId** property is deprecated and will stop returning data on May 31, 2024. Going forward, use the **domainJoinConfigurations** property. |
| windowsSettings (deprecated) | [cloudPcWindowsSettings](resources/cloudpcwindowssettings) | Specific Windows settings to configure during the creation of Cloud PCs for this provisioning policy. Supports `$select`. The **windowsSettings** property is deprecated and will stop returning data on January 31, 2024. Going forward, use the **windowsSetting** property. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/provisioningPolicies
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.cloudPcProvisioningPolicy",
    "description": "Description value",
    "displayName": "Display Name value",
    "domainJoinConfiguration": {
        "domainJoinType": "hybridAzureADJoin",
        "onPremisesConnectionId": "16ee6c71-fc10-438b-88ac-daa1ccafffff"
    },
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
    "id": "1d164206-bf41-4fd2-8424-a3192d39ffff",
    "enableSingleSignOn": true,
    "imageDisplayName": "Windows-10 19h1-evd",
    "imageId": "MicrosoftWindowsDesktop_Windows-10_19h1-evd",
    "imageType":"gallery",
    "onPremisesConnectionId": "4e47d0f6-6f77-44f0-8893-c0fe1701ffff",
    "windowsSettings": {
        "language": "en-US"
    },
    "windowsSetting": {
        "locale": "en-US"
    },
    "provisioningType": "dedicated",
    "userExperienceType": "cloudPc",
    "userSettingsPersistenceConfiguration": {
        "userSettingsPersistenceEnabled": true,
        "userSettingsPersistenceStorageSizeCategory": "fourGB"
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
  "@odata.type": "#microsoft.graph.cloudPcProvisioningPolicy",
  "description": "Description value",
  "displayName": "Display Name value",
  "domainJoinConfiguration": {
      "onPremisesConnectionId": "4e47d0f6-6f77-44f0-8893-c0fe1701ffff",
      "type": "hybridAzureADJoin"
  },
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
      "managedType": "notManaged",
      "profile": null
  },
  "autopatch": {
      "autopatchGroupId": null
  },
  "autopilotConfiguration": null,
  "enableSingleSignOn": true,
  "id": "1d164206-bf41-4fd2-8424-a3192d39ffff",
  "imageDisplayName": "Windows-10 19h1-evd",
  "imageId": "MicrosoftWindowsDesktop_Windows-10_19h1-evd",
  "imageType":"gallery",
  "onPremisesConnectionId": "4e47d0f6-6f77-44f0-8893-c0fe1701ffff",
  "windowsSettings": {
    "language": "en-US"
  },
  "windowsSetting": {
      "locale": "en-US"
  },
  "managedBy": "windows365",
  "provisioningType": "dedicated",
  "userSettingsPersistenceConfiguration": {
      "userSettingsPersistenceEnabled": true,
      "userSettingsPersistenceStorageSizeCategory": "fourGB"
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-post-provisioningpolicies?view=graph-rest-1.0&accept=text/markdown)
