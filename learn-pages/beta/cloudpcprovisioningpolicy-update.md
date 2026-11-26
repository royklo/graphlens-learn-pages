---
ms.date: 2024-10-01T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 81b33d22bd6e0c616e8aa07481b40f9c07f94e20
---

# Update cloudPcProvisioningPolicy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) object.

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
PATCH /deviceManagement/virtualEndpoint/provisioningPolicies/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy) object.

The following table shows the properties that can be updated for the [cloudPcProvisioningPolicy](resources/cloudpcprovisioningpolicy).

| Property | Type | Description |
| --- | --- | --- |
| autopatch | [cloudPcProvisioningPolicyAutopatch](resources/cloudpcprovisioningpolicyautopatch) | Indicates the Windows Autopatch settings for Cloud PCs using this provisioning policy. The settings take effect when the tenant enrolls in Autopatch and the **managedType** of the **microsoftManagedDesktop** property is set as `starterManaged`. When you update a provisioning policy with **autopatch**, you must use a delegated token and the signed-in user must have the Intune Administrator role. |
| autopilotConfiguration | [cloudPcAutopilotConfiguration](resources/cloudpcautopilotconfiguration) | The specific settings for Windows Autopilot that enable Windows 365 customers to experience it on Cloud PC. Updating **autopilotConfiguration** requires the permissions listed in the **Permissions** section for this API. In delegated scenarios, the signed-in user must also have the `Microsoft.Intune/DeviceConfigurations/Assign` Intune RBAC permission. |
| description | String | The provisioning policy description. |
| displayName | String | The display name for the provisioning policy. |
| domainJoinConfigurations | [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) collection | Specifies a list ordered by priority on how Cloud PCs join Microsoft Entra ID. |
| enableSingleSignOn | Boolean | `True` if the provisioned Cloud PC can be accessed by single sign-on. `False` indicates that the provisioned Cloud PC doesn't support this feature. Default value is `false`. Windows 365 users can use single sign-on to authenticate to Microsoft Entra ID with passwordless options (for example, FIDO keys) to access their Cloud PC. Optional. |
| imageDisplayName | String | The display name for the OS image you're provisioning. |
| imageId | String | The ID of the OS image you want to provision on Cloud PCs. The format for a gallery type image is: {publisher\_offer\_sku}. Supported values for each of the parameters are as follows: <br>- publisher: Microsoftwindowsdesktop.<br>- offer: windows-ent-cpc.<br>- sku: 21h1-ent-cpc-m365, 21h1-ent-cpc-os, 20h2-ent-cpc-m365, 20h2-ent-cpc-os, 20h1-ent-cpc-m365, 20h1-ent-cpc-os, 19h2-ent-cpc-m365 and 19h2-ent-cpc-os. |
| imageType | cloudPcProvisioningPolicyImageType | The type of OS image (custom or gallery) you want to provision on Cloud PCs. The possible values are: `gallery`, `custom`. |
| microsoftManagedDesktop | [microsoftManagedDesktop](resources/microsoftmanageddesktop) | The specific settings to **microsoftManagedDesktop** that enables Microsoft Managed Desktop customers to get device managed experience for Cloud PC. To enable **microsoftManagedDesktop** to provide more value, an admin needs to specify certain settings in it. |
| snapshotResetMode | [cloudPcSnapshotResetMode](resources/cloudpcprovisioningpolicy#cloudpcsnapshotresetmode-values) | Indicates whether snapshot reset is available for this provisioning policy. The possible values are: `notApplicable`, `enabled`, `disabled`, `unknownFutureValue`. The default value is `notApplicable`. |
| userSettingsPersistenceConfiguration | [cloudPcUserSettingsPersistenceConfiguration](resources/cloudpcusersettingspersistenceconfiguration) | Indicates specific settings that enable the persistence of user application settings between Cloud PC sessions. The default value is `null`. This feature is only available for Cloud PC provisioning policies of type `sharedByEntraGroup`. Supports `$select`. |
| windowsSetting | [cloudPcWindowsSettings](resources/cloudpcwindowssetting) | Indicates a specific Windows setting to configure during the creation of Cloud PCs for this provisioning policy. Supports `$select`. |
| domainJoinConfiguration (deprecated) | [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) | Specifies how Cloud PCs join Microsoft Entra ID. The **domainJoinConfiguration** property is deprecated and will stop returning data on May 31, 2024. Going forward, use the **domainJoinConfigurations** property. |
| onPremisesConnectionId (deprecated) | String | The ID of the cloudPcOnPremisesConnection. To ensure that Cloud PCs have network connectivity and that they domain join, choose a connection with a virtual network that’s validated by the Cloud PC service. The **onPremisesConnectionId** property is deprecated and will stop returning data on May 31, 2024. Going forward, use the **domainJoinConfigurations** property. |
| windowsSettings (deprecated) | [cloudPcWindowsSettings](resources/cloudpcwindowssettings) | Specific Windows settings to configure during the creation of Cloud PCs for this provisioning policy. Supports `$select`. The **windowsSettings** property is deprecated and will stop returning data on January 31, 2024. Going forward, use the **windowsSetting** property. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/provisioningPolicies/1d164206-bf41-4fd2-8424-a3192d39ffff
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.cloudPcProvisioningPolicy",
  "displayName": "HR provisioning policy",
  "description": "Provisioning policy for India HR employees",
  "onPremisesConnectionId": "4e47d0f6-6f77-44f0-8893-c0fe1701ffff",
  "imageId": "Image ID value",
  "imageDisplayName": "Image Display Name value",
  "imageType": "custom",
  "windowsSettings": {
    "language": "en-US"
  },
  "windowsSetting": {
    "locale": "en-US"
  },
  "microsoftManagedDesktop": {
    "managedType": "starterManaged",
    "profile": null
  },
  "autopatch": {
    "autopatchGroupId": "91197a0b-3a74-408d-ba88-bce3fdc4e5eb"
  },
  "autopilotConfiguration": {
    "devicePreparationProfileId": "59e5d3d2-ec68-4bfe-9693-27975b318990",
    "applicationTimeoutInMinutes": 30,
    "onFailureDeviceAccessDenied": false
  },
  "userSettingsPersistenceConfiguration": {
    "userSettingsPersistenceEnabled": false,
    "userSettingsPersistenceStorageSizeCategory": "fourGB"
  }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/cloudpcprovisioningpolicy-update?view=graph-rest-1.0&accept=text/markdown)
