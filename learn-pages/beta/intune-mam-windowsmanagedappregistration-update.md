---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update windowsManagedAppRegistration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [windowsManagedAppRegistration](resources/intune-mam-windowsmanagedappregistration) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/managedAppRegistrations/{managedAppRegistrationId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [windowsManagedAppRegistration](resources/intune-mam-windowsmanagedappregistration) object.

The following table shows the properties that are required when you create the [windowsManagedAppRegistration](resources/intune-mam-windowsmanagedappregistration).

| Property | Type | Description |
| --- | --- | --- |
| createdDateTime | DateTimeOffset | Date and time of creation Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| lastSyncDateTime | DateTimeOffset | Date and time of last the app synced with management service. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| applicationVersion | String | App version Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| managementSdkVersion | String | App management SDK version Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| platformVersion | String | Operating System version Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| deviceType | String | Host device type Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| deviceTag | String | App management SDK generated tag, which helps relate apps hosted on the same device. Not guaranteed to relate apps in all conditions. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| deviceName | String | Host device name Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| managedDeviceId | String | The Managed Device identifier of the host device. Value could be empty even when the host device is managed. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| azureADDeviceId | String | The Azure Active Directory Device identifier of the host device. Value could be empty even when the host device is Azure Active Directory registered. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| deviceModel | String | The device model for the current app registration Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| deviceManufacturer | String | The device manufacturer for the current app registration Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| flaggedReasons | [managedAppFlaggedReason](resources/intune-mam-managedappflaggedreason) collection | Zero or more reasons an app registration is flagged. E.g. app running on rooted device Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration). Possible values are: `none`, `rootedDevice`, `androidBootloaderUnlocked`, `androidFactoryRomModified`. |
| userId | String | The user Id to who this app registration belongs. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| appIdentifier | [mobileAppIdentifier](resources/intune-mam-mobileappidentifier) | The app package Identifier Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| id | String | Key of the entity. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |
| version | String | Version of the entity. Inherited from [managedAppRegistration](resources/intune-mam-managedappregistration) |

## Response

If successful, this method returns a `200 OK` response code and an updated [windowsManagedAppRegistration](resources/intune-mam-windowsmanagedappregistration) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/managedAppRegistrations/{managedAppRegistrationId}
Content-type: application/json
Content-length: 838

{
  "@odata.type": "#microsoft.graph.windowsManagedAppRegistration",
  "lastSyncDateTime": "2017-01-01T00:02:49.3205976-08:00",
  "applicationVersion": "Application Version value",
  "managementSdkVersion": "Management Sdk Version value",
  "platformVersion": "Platform Version value",
  "deviceType": "Device Type value",
  "deviceTag": "Device Tag value",
  "deviceName": "Device Name value",
  "managedDeviceId": "Managed Device Id value",
  "azureADDeviceId": "Azure ADDevice Id value",
  "deviceModel": "Device Model value",
  "deviceManufacturer": "Device Manufacturer value",
  "flaggedReasons": [
    "rootedDevice"
  ],
  "userId": "User Id value",
  "appIdentifier": {
    "@odata.type": "microsoft.graph.windowsAppIdentifier",
    "windowsAppId": "Windows App Id value"
  },
  "version": "Version value"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 946

{
  "@odata.type": "#microsoft.graph.windowsManagedAppRegistration",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastSyncDateTime": "2017-01-01T00:02:49.3205976-08:00",
  "applicationVersion": "Application Version value",
  "managementSdkVersion": "Management Sdk Version value",
  "platformVersion": "Platform Version value",
  "deviceType": "Device Type value",
  "deviceTag": "Device Tag value",
  "deviceName": "Device Name value",
  "managedDeviceId": "Managed Device Id value",
  "azureADDeviceId": "Azure ADDevice Id value",
  "deviceModel": "Device Model value",
  "deviceManufacturer": "Device Manufacturer value",
  "flaggedReasons": [
    "rootedDevice"
  ],
  "userId": "User Id value",
  "appIdentifier": {
    "@odata.type": "microsoft.graph.windowsAppIdentifier",
    "windowsAppId": "Windows App Id value"
  },
  "id": "fc3a5f7f-5f7f-fc3a-7f5f-3afc7f5f3afc",
  "version": "Version value"
}
```