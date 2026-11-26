---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update windows10EnrollmentCompletionPageConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [windows10EnrollmentCompletionPageConfiguration](resources/intune-onboarding-windows10enrollmentcompletionpageconfiguration) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementServiceConfig.ReadWrite.All, DeviceManagementConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementServiceConfig.ReadWrite.All, DeviceManagementConfiguration.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceManagement/deviceEnrollmentConfigurations/{deviceEnrollmentConfigurationId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [windows10EnrollmentCompletionPageConfiguration](resources/intune-onboarding-windows10enrollmentcompletionpageconfiguration) object.

The following table shows the properties that are required when you create the [windows10EnrollmentCompletionPageConfiguration](resources/intune-onboarding-windows10enrollmentcompletionpageconfiguration).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Unique Identifier for the account Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| displayName | String | The display name of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| description | String | The description of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| priority | Int32 | Priority is used when a user exists in multiple groups that are assigned enrollment configuration. Users are subject only to the configuration with the lowest priority value. Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| createdDateTime | DateTimeOffset | Created date time in UTC of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| lastModifiedDateTime | DateTimeOffset | Last modified date time in UTC of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| version | Int32 | The version of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| roleScopeTagIds | String collection | Optional role scope tags for the enrollment restrictions. Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration) |
| deviceEnrollmentConfigurationType | [deviceEnrollmentConfigurationType](resources/intune-onboarding-deviceenrollmentconfigurationtype) | Support for Enrollment Configuration Type Inherited from [deviceEnrollmentConfiguration](resources/intune-shared-deviceenrollmentconfiguration). Possible values are: `unknown`, `limit`, `platformRestrictions`, `windowsHelloForBusiness`, `defaultLimit`, `defaultPlatformRestrictions`, `defaultWindowsHelloForBusiness`, `defaultWindows10EnrollmentCompletionPageConfiguration`, `windows10EnrollmentCompletionPageConfiguration`, `deviceComanagementAuthorityConfiguration`, `singlePlatformRestriction`, `unknownFutureValue`, `enrollmentNotificationsConfiguration`, `windowsRestore`. |
| showInstallationProgress | Boolean | When TRUE, shows installation progress to user. When false, hides installation progress. The default is false. |
| blockDeviceSetupRetryByUser | Boolean | When TRUE, blocks user from retrying the setup on installation failure. When false, user is allowed to retry. The default is false. |
| allowDeviceResetOnInstallFailure | Boolean | When TRUE, allows device reset on installation failure. When false, reset is blocked. The default is false. |
| allowLogCollectionOnInstallFailure | Boolean | When TRUE, allows log collection on installation failure. When false, log collection is not allowed. The default is false. |
| customErrorMessage | String | The custom error message to show upon installation failure. Max length is 10000. example: "Setup could not be completed. Please try again or contact your support person for help." |
| installProgressTimeoutInMinutes | Int32 | The installation progress timeout in minutes. Default is 60 minutes. |
| allowDeviceUseOnInstallFailure | Boolean | When TRUE, allows the user to continue using the device on installation failure. When false, blocks the user on installation failure. The default is false. |
| selectedMobileAppIds | String collection | Selected applications to track the installation status. It is in the form of an array of GUIDs. |
| allowNonBlockingAppInstallation | Boolean | When TRUE, ESP (Enrollment Status Page) installs all required apps targeted during technician phase and ignores any failures for non-blocking apps. When FALSE, ESP fails on any error during app install. The default is false. |
| installQualityUpdates | Boolean | Allows quality updates installation during OOBE |
| trackInstallProgressForAutopilotOnly | Boolean | When TRUE, installation progress is tracked for only Autopilot enrollment scenarios. When false, other scenarios are tracked as well. The default is false. |
| disableUserStatusTrackingAfterFirstUser | Boolean | When TRUE, disables showing installation progress for first user post enrollment. When false, enables showing progress. The default is false. |

## Response

If successful, this method returns a `200 OK` response code and an updated [windows10EnrollmentCompletionPageConfiguration](resources/intune-onboarding-windows10enrollmentcompletionpageconfiguration) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/deviceEnrollmentConfigurations/{deviceEnrollmentConfigurationId}
Content-type: application/json
Content-length: 873

{
  "@odata.type": "#microsoft.graph.windows10EnrollmentCompletionPageConfiguration",
  "displayName": "Display Name value",
  "description": "Description value",
  "priority": 8,
  "version": 7,
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "deviceEnrollmentConfigurationType": "limit",
  "showInstallationProgress": true,
  "blockDeviceSetupRetryByUser": true,
  "allowDeviceResetOnInstallFailure": true,
  "allowLogCollectionOnInstallFailure": true,
  "customErrorMessage": "Custom Error Message value",
  "installProgressTimeoutInMinutes": 15,
  "allowDeviceUseOnInstallFailure": true,
  "selectedMobileAppIds": [
    "Selected Mobile App Ids value"
  ],
  "allowNonBlockingAppInstallation": true,
  "installQualityUpdates": true,
  "trackInstallProgressForAutopilotOnly": true,
  "disableUserStatusTrackingAfterFirstUser": true
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1045

{
  "@odata.type": "#microsoft.graph.windows10EnrollmentCompletionPageConfiguration",
  "id": "77bf8248-8248-77bf-4882-bf774882bf77",
  "displayName": "Display Name value",
  "description": "Description value",
  "priority": 8,
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "version": 7,
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "deviceEnrollmentConfigurationType": "limit",
  "showInstallationProgress": true,
  "blockDeviceSetupRetryByUser": true,
  "allowDeviceResetOnInstallFailure": true,
  "allowLogCollectionOnInstallFailure": true,
  "customErrorMessage": "Custom Error Message value",
  "installProgressTimeoutInMinutes": 15,
  "allowDeviceUseOnInstallFailure": true,
  "selectedMobileAppIds": [
    "Selected Mobile App Ids value"
  ],
  "allowNonBlockingAppInstallation": true,
  "installQualityUpdates": true,
  "trackInstallProgressForAutopilotOnly": true,
  "disableUserStatusTrackingAfterFirstUser": true
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/intune-onboarding-windows10enrollmentcompletionpageconfiguration-update?view=graph-rest-1.0&accept=text/markdown)
