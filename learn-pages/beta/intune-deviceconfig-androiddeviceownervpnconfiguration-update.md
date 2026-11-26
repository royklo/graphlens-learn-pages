---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update androidDeviceOwnerVpnConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [androidDeviceOwnerVpnConfiguration](resources/intune-deviceconfig-androiddeviceownervpnconfiguration) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}/groupAssignments/{deviceConfigurationGroupAssignmentId}/deviceConfiguration
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}/microsoft.graph.windowsDomainJoinConfiguration/networkAccessConfigurations/{deviceConfigurationId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [androidDeviceOwnerVpnConfiguration](resources/intune-deviceconfig-androiddeviceownervpnconfiguration) object.

The following table shows the properties that are required when you create the [androidDeviceOwnerVpnConfiguration](resources/intune-deviceconfig-androiddeviceownervpnconfiguration).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| lastModifiedDateTime | DateTimeOffset | DateTime the object was last modified. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| roleScopeTagIds | String collection | List of Scope Tags for this Entity instance. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| supportsScopeTags | Boolean | Indicates whether or not the underlying Device Configuration supports the assignment of scope tags. Assigning to the ScopeTags property is not allowed when this value is false and entities will not be visible to scoped users. This occurs for Legacy policies created in Silverlight and can be resolved by deleting and recreating the policy in the Azure Portal. This property is read-only. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleOsEdition | [deviceManagementApplicabilityRuleOsEdition](resources/intune-deviceconfig-devicemanagementapplicabilityruleosedition) | The OS edition applicability for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleOsVersion | [deviceManagementApplicabilityRuleOsVersion](resources/intune-deviceconfig-devicemanagementapplicabilityruleosversion) | The OS version applicability rule for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleDeviceMode | [deviceManagementApplicabilityRuleDeviceMode](resources/intune-deviceconfig-devicemanagementapplicabilityruledevicemode) | The device mode applicability rule for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| createdDateTime | DateTimeOffset | DateTime the object was created. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| description | String | Admin provided description of the Device Configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| displayName | String | Admin provided name of the device configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| version | Int32 | Version of the device configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| authenticationMethod | [vpnAuthenticationMethod](resources/intune-deviceconfig-vpnauthenticationmethod) | Authentication method. Inherited from [vpnConfiguration](resources/intune-deviceconfig-vpnconfiguration). Possible values are: `certificate`, `usernameAndPassword`, `sharedSecret`, `derivedCredential`, `azureAD`. |
| connectionName | String | Connection name displayed to the user. Inherited from [vpnConfiguration](resources/intune-deviceconfig-vpnconfiguration) |
| role | String | Role when connection type is set to Pulse Secure. Inherited from [vpnConfiguration](resources/intune-deviceconfig-vpnconfiguration) |
| realm | String | Realm when connection type is set to Pulse Secure. Inherited from [vpnConfiguration](resources/intune-deviceconfig-vpnconfiguration) |
| servers | [vpnServer](resources/intune-deviceconfig-vpnserver) collection | List of VPN Servers on the network. Make sure end users can access these network locations. This collection can contain a maximum of 500 elements. Inherited from [vpnConfiguration](resources/intune-deviceconfig-vpnconfiguration) |
| connectionType | [androidVpnConnectionType](resources/intune-deviceconfig-androidvpnconnectiontype) | Connection type. Possible values are: `ciscoAnyConnect`, `pulseSecure`, `f5EdgeClient`, `dellSonicWallMobileConnect`, `checkPointCapsuleVpn`, `citrix`, `microsoftTunnel`, `netMotionMobility`, `microsoftProtect`. |
| proxyServer | [vpnProxyServer](resources/intune-deviceconfig-vpnproxyserver) | Proxy server. |
| targetedPackageIds | String collection | Targeted App package IDs. |
| targetedMobileApps | [appListItem](resources/intune-deviceconfig-applistitem) collection | Targeted mobile apps. This collection can contain a maximum of 500 elements. |
| alwaysOn | Boolean | Whether or not to enable always-on VPN connection. |
| alwaysOnLockdown | Boolean | If always-on VPN connection is enabled, whether or not to lock network traffic when that VPN is disconnected. |
| microsoftTunnelSiteId | String | Microsoft Tunnel site ID. |
| proxyExclusionList | String collection | List of hosts to exclude using the proxy on connections for. These hosts can use wildcards such as \*.example.com. |
| customData | [keyValue](resources/intune-deviceconfig-keyvalue) collection | Custom data to define key/value pairs specific to a VPN provider. This collection can contain a maximum of 25 elements. |
| customKeyValueData | [keyValuePair](resources/intune-deviceconfig-keyvaluepair) collection | Custom data to define key/value pairs specific to a VPN provider. This collection can contain a maximum of 25 elements. |

## Response

If successful, this method returns a `200 OK` response code and an updated [androidDeviceOwnerVpnConfiguration](resources/intune-deviceconfig-androiddeviceownervpnconfiguration) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/deviceConfigurations/{deviceConfigurationId}
Content-type: application/json
Content-length: 2450

{
  "@odata.type": "#microsoft.graph.androidDeviceOwnerVpnConfiguration",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "supportsScopeTags": true,
  "deviceManagementApplicabilityRuleOsEdition": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsEdition",
    "osEditionTypes": [
      "windows10EnterpriseN"
    ],
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleOsVersion": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsVersion",
    "minOSVersion": "Min OSVersion value",
    "maxOSVersion": "Max OSVersion value",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleDeviceMode": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleDeviceMode",
    "deviceMode": "sModeConfiguration",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "authenticationMethod": "usernameAndPassword",
  "connectionName": "Connection Name value",
  "role": "Role value",
  "realm": "Realm value",
  "servers": [
    {
      "@odata.type": "microsoft.graph.vpnServer",
      "description": "Description value",
      "address": "Address value",
      "isDefaultServer": true
    }
  ],
  "connectionType": "pulseSecure",
  "proxyServer": {
    "@odata.type": "microsoft.graph.vpnProxyServer",
    "automaticConfigurationScriptUrl": "https://example.com/automaticConfigurationScriptUrl/",
    "address": "Address value",
    "port": 4
  },
  "targetedPackageIds": [
    "Targeted Package Ids value"
  ],
  "targetedMobileApps": [
    {
      "@odata.type": "microsoft.graph.appListItem",
      "name": "Name value",
      "publisher": "Publisher value",
      "appStoreUrl": "https://example.com/appStoreUrl/",
      "appId": "App Id value"
    }
  ],
  "alwaysOn": true,
  "alwaysOnLockdown": true,
  "microsoftTunnelSiteId": "Microsoft Tunnel Site Id value",
  "proxyExclusionList": [
    "Proxy Exclusion List value"
  ],
  "customData": [
    {
      "@odata.type": "microsoft.graph.keyValue",
      "key": "Key value",
      "value": "Value value"
    }
  ],
  "customKeyValueData": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 2622

{
  "@odata.type": "#microsoft.graph.androidDeviceOwnerVpnConfiguration",
  "id": "972962e3-62e3-9729-e362-2997e3622997",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "supportsScopeTags": true,
  "deviceManagementApplicabilityRuleOsEdition": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsEdition",
    "osEditionTypes": [
      "windows10EnterpriseN"
    ],
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleOsVersion": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsVersion",
    "minOSVersion": "Min OSVersion value",
    "maxOSVersion": "Max OSVersion value",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleDeviceMode": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleDeviceMode",
    "deviceMode": "sModeConfiguration",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "authenticationMethod": "usernameAndPassword",
  "connectionName": "Connection Name value",
  "role": "Role value",
  "realm": "Realm value",
  "servers": [
    {
      "@odata.type": "microsoft.graph.vpnServer",
      "description": "Description value",
      "address": "Address value",
      "isDefaultServer": true
    }
  ],
  "connectionType": "pulseSecure",
  "proxyServer": {
    "@odata.type": "microsoft.graph.vpnProxyServer",
    "automaticConfigurationScriptUrl": "https://example.com/automaticConfigurationScriptUrl/",
    "address": "Address value",
    "port": 4
  },
  "targetedPackageIds": [
    "Targeted Package Ids value"
  ],
  "targetedMobileApps": [
    {
      "@odata.type": "microsoft.graph.appListItem",
      "name": "Name value",
      "publisher": "Publisher value",
      "appStoreUrl": "https://example.com/appStoreUrl/",
      "appId": "App Id value"
    }
  ],
  "alwaysOn": true,
  "alwaysOnLockdown": true,
  "microsoftTunnelSiteId": "Microsoft Tunnel Site Id value",
  "proxyExclusionList": [
    "Proxy Exclusion List value"
  ],
  "customData": [
    {
      "@odata.type": "microsoft.graph.keyValue",
      "key": "Key value",
      "value": "Value value"
    }
  ],
  "customKeyValueData": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ]
}
```