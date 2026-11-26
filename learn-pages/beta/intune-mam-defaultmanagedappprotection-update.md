---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-17T00:37:00.0000000Z
git_commit_id: 8b52aa93c9c8d9618282f2219f9d0220adfbc038
---

# Update defaultManagedAppProtection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [defaultManagedAppProtection](resources/intune-mam-defaultmanagedappprotection) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/defaultManagedAppProtections/{defaultManagedAppProtectionId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [defaultManagedAppProtection](resources/intune-mam-defaultmanagedappprotection) object.

The following table shows the properties that are required when you create the [defaultManagedAppProtection](resources/intune-mam-defaultmanagedappprotection).

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Policy display name. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| description | String | The policy's description. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| createdDateTime | DateTimeOffset | The date and time the policy was created. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| lastModifiedDateTime | DateTimeOffset | Last time the policy was modified. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| roleScopeTagIds | String collection | List of Scope Tags for this Entity instance. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| id | String | Key of the entity. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| version | String | Version of the entity. Inherited from [managedAppPolicy](resources/intune-mam-managedapppolicy) |
| periodOfflineBeforeAccessCheck | Duration | The period after which access is checked when the device is not connected to the internet. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| periodOnlineBeforeAccessCheck | Duration | The period after which access is checked when the device is connected to the internet. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| allowedInboundDataTransferSources | [managedAppDataTransferLevel](resources/intune-mam-managedappdatatransferlevel) | Sources from which data is allowed to be transferred. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `allApps`, `managedApps`, `none`. |
| allowedOutboundDataTransferDestinations | [managedAppDataTransferLevel](resources/intune-mam-managedappdatatransferlevel) | Destinations to which data is allowed to be transferred. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `allApps`, `managedApps`, `none`. |
| organizationalCredentialsRequired | Boolean | Indicates whether organizational credentials are required for app use. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| allowedOutboundClipboardSharingLevel | [managedAppClipboardSharingLevel](resources/intune-mam-managedappclipboardsharinglevel) | The level to which the clipboard may be shared between apps on the managed device. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `allApps`, `managedAppsWithPasteIn`, `managedApps`, `blocked`. |
| dataBackupBlocked | Boolean | Indicates whether the backup of a managed app's data is blocked. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| deviceComplianceRequired | Boolean | Indicates whether device compliance is required. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| managedBrowserToOpenLinksRequired | Boolean | Indicates whether internet links should be opened in the managed browser app, or any custom browser specified by CustomBrowserProtocol (for iOS) or CustomBrowserPackageId/CustomBrowserDisplayName (for Android) Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| saveAsBlocked | Boolean | Indicates whether users may use the "Save As" menu item to save a copy of protected files. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| periodOfflineBeforeWipeIsEnforced | Duration | The amount of time an app is allowed to remain disconnected from the internet before all managed data it is wiped. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| pinRequired | Boolean | Indicates whether an app-level pin is required. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| maximumPinRetries | Int32 | Maximum number of incorrect pin retry attempts before the managed app is either blocked or wiped. Valid values 1 to 65535 Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| simplePinBlocked | Boolean | Indicates whether simplePin is blocked. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumPinLength | Int32 | Minimum pin length required for an app-level pin if PinRequired is set to True Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| pinCharacterSet | [managedAppPinCharacterSet](resources/intune-mam-managedapppincharacterset) | Character set which may be used for an app-level pin if PinRequired is set to True. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `numeric`, `alphanumericAndSymbol`. |
| periodBeforePinReset | Duration | TimePeriod before the all-level pin must be reset if PinRequired is set to True. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| allowedDataStorageLocations | [managedAppDataStorageLocation](resources/intune-mam-managedappdatastoragelocation) collection | Data storage locations where a user may store managed data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `oneDriveForBusiness`, `sharePoint`, `box`, `localStorage`, `photoLibrary`, `iManage`, `egnyte`, `unknownFutureValue`. |
| contactSyncBlocked | Boolean | Indicates whether contacts can be synced to the user's device. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| printBlocked | Boolean | Indicates whether printing is allowed from managed apps. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| fingerprintBlocked | Boolean | Indicates whether use of the fingerprint reader is allowed in place of a pin if PinRequired is set to True. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| disableAppPinIfDevicePinIsSet | Boolean | Indicates whether use of the app pin is required if the device pin is set. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| maximumRequiredOsVersion | String | Versions bigger than the specified version will block the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| maximumWarningOsVersion | String | Versions bigger than the specified version will block the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| maximumWipeOsVersion | String | Versions bigger than the specified version will block the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumRequiredOsVersion | String | Versions less than the specified version will block the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumWarningOsVersion | String | Versions less than the specified version will result in warning message on the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumRequiredAppVersion | String | Versions less than the specified version will block the managed app from accessing company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumWarningAppVersion | String | Versions less than the specified version will result in warning message on the managed app. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumWipeOsVersion | String | Versions less than or equal to the specified version will wipe the managed app and the associated company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| minimumWipeAppVersion | String | Versions less than or equal to the specified version will wipe the managed app and the associated company data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| appActionIfDeviceComplianceRequired | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or wipe, when the device is either rooted or jailbroken, if DeviceComplianceRequired is set to true. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| appActionIfMaximumPinRetriesExceeded | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or wipe, based on maximum number of incorrect pin retry attempts. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| pinRequiredInsteadOfBiometricTimeout | Duration | Timeout in minutes for an app pin instead of non biometrics passcode Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| allowedOutboundClipboardSharingExceptionLength | Int32 | Specify the number of characters that may be cut or copied from Org data and accounts to any application. This setting overrides the AllowedOutboundClipboardSharingLevel restriction. Default value of '0' means no exception is allowed. Valid values 0 to 65535 Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| notificationRestriction | [managedAppNotificationRestriction](resources/intune-mam-managedappnotificationrestriction) | Specify app notification restriction Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `allow`, `blockOrganizationalData`, `block`. |
| previousPinBlockCount | Int32 | Requires a pin to be unique from the number specified in this property. Valid values 0 to 24 Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| managedBrowser | [managedBrowserType](resources/intune-mam-managedbrowsertype) | Indicates in which managed browser(s) that internet links should be opened. When this property is configured, ManagedBrowserToOpenLinksRequired should be true. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `notConfigured`, `microsoftEdge`. |
| maximumAllowedDeviceThreatLevel | [managedAppDeviceThreatLevel](resources/intune-mam-managedappdevicethreatlevel) | Maximum allowed device threat level, as reported by the MTD app Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `notConfigured`, `secured`, `low`, `medium`, `high`. |
| mobileThreatDefenseRemediationAction | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Determines what action to take if the mobile threat defense threat threshold isn't met. Warn isn't a supported value for this property Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| mobileThreatDefensePartnerPriority | [mobileThreatDefensePartnerPriority](resources/intune-mam-mobilethreatdefensepartnerpriority) | Indicates how to prioritize which Mobile Threat Defense (MTD) partner is enabled for a given platform, when more than one is enabled. An app can only be actively using a single Mobile Threat Defense partner. When NULL, Microsoft Defender will be given preference. Otherwise setting the value to defenderOverThirdPartyPartner or thirdPartyPartnerOverDefender will make explicit which partner to prioritize. Possible values are: null, defenderOverThirdPartyPartner, thirdPartyPartnerOverDefender and unknownFutureValue. Default value is null Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `defenderOverThirdPartyPartner`, `thirdPartyPartnerOverDefender`, `unknownFutureValue`. |
| blockDataIngestionIntoOrganizationDocuments | Boolean | Indicates whether a user can bring data into org documents. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| allowedDataIngestionLocations | [managedAppDataIngestionLocation](resources/intune-mam-managedappdataingestionlocation) collection | Data storage locations where a user may store managed data. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `oneDriveForBusiness`, `sharePoint`, `camera`, `photoLibrary`. |
| appActionIfUnableToAuthenticateUser | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | If set, it will specify what action to take in the case where the user is unable to checkin because their authentication token is invalid. This happens when the user is deleted or disabled in AAD. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| dialerRestrictionLevel | [managedAppPhoneNumberRedirectLevel](resources/intune-mam-managedappphonenumberredirectlevel) | The classes of dialer apps that are allowed to click-to-open a phone number. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `allApps`, `managedApps`, `customApp`, `blocked`. |
| gracePeriodToBlockAppsDuringOffClockHours | Duration | A grace period before blocking app access during off clock hours. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection) |
| protectedMessagingRedirectAppType | [messagingRedirectAppType](resources/intune-mam-messagingredirectapptype) | Defines how app messaging redirection is protected by an App Protection Policy. Default is anyApp. Inherited from [managedAppProtection](resources/intune-mam-managedappprotection). Possible values are: `anyApp`, `anyManagedApp`, `specificApps`, `blocked`. |
| appDataEncryptionType | [managedAppDataEncryptionType](resources/intune-mam-managedappdataencryptiontype) | Type of encryption which should be used for data in a managed app. (iOS Only). Possible values are: `useDeviceSettings`, `afterDeviceRestart`, `whenDeviceLockedExceptOpenFiles`, `whenDeviceLocked`. |
| screenCaptureBlocked | Boolean | Indicates whether screen capture is blocked. (Android only) |
| allowWidgetContentSync | Boolean | Indicates if content sync for widgets is allowed for iOS on App Protection Policies |
| encryptAppData | Boolean | Indicates whether managed-app data should be encrypted. (Android only) |
| disableAppEncryptionIfDeviceEncryptionIsEnabled | Boolean | When this setting is enabled, app level encryption is disabled if device level encryption is enabled. (Android only) |
| minimumRequiredSdkVersion | String | Versions less than the specified version will block the managed app from accessing company data. (iOS Only) |
| customSettings | [keyValuePair](resources/intune-mam-keyvaluepair) collection | A set of string key and string value pairs to be sent to the affected users, unalterned by this service |
| deployedAppCount | Int32 | Count of apps to which the current policy is deployed. |
| minimumRequiredPatchVersion | String | Define the oldest required Android security patch level a user can have to gain secure access to the app. (Android only) |
| minimumWarningPatchVersion | String | Define the oldest recommended Android security patch level a user can have for secure access to the app. (Android only) |
| exemptedAppProtocols | [keyValuePair](resources/intune-mam-keyvaluepair) collection | iOS Apps in this list will be exempt from the policy and will be able to receive data from managed apps. (iOS Only) |
| exemptedAppPackages | [keyValuePair](resources/intune-mam-keyvaluepair) collection | Android App packages in this list will be exempt from the policy and will be able to receive data from managed apps. (Android only) |
| faceIdBlocked | Boolean | Indicates whether use of the FaceID is allowed in place of a pin if PinRequired is set to True. (iOS Only) |
| minimumWipeSdkVersion | String | Versions less than the specified version will block the managed app from accessing company data. |
| minimumWipePatchVersion | String | Android security patch level less than or equal to the specified value will wipe the managed app and the associated company data. (Android only) |
| allowedIosDeviceModels | String | Semicolon seperated list of device models allowed, as a string, for the managed app to work. (iOS Only) |
| appActionIfIosDeviceModelNotAllowed | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or wipe, if the specified device model is not allowed. (iOS Only). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| allowedAndroidDeviceManufacturers | String | Semicolon seperated list of device manufacturers allowed, as a string, for the managed app to work. (Android only) |
| appActionIfAndroidDeviceManufacturerNotAllowed | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or wipe, if the specified device manufacturer is not allowed. (Android only). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| thirdPartyKeyboardsBlocked | Boolean | Defines if third party keyboards are allowed while accessing a managed app. (iOS Only) |
| filterOpenInToOnlyManagedApps | Boolean | Defines if open-in operation is supported from the managed app to the filesharing locations selected. This setting only applies when AllowedOutboundDataTransferDestinations is set to ManagedApps and DisableProtectionOfManagedOutboundOpenInData is set to False. (iOS Only) |
| disableProtectionOfManagedOutboundOpenInData | Boolean | Disable protection of data transferred to other apps through IOS OpenIn option. This setting is only allowed to be True when AllowedOutboundDataTransferDestinations is set to ManagedApps. (iOS Only) |
| protectInboundDataFromUnknownSources | Boolean | Protect incoming data from unknown source. This setting is only allowed to be True when AllowedInboundDataTransferSources is set to AllApps. (iOS Only) |
| requiredAndroidSafetyNetDeviceAttestationType | [androidManagedAppSafetyNetDeviceAttestationType](resources/intune-mam-androidmanagedappsafetynetdeviceattestationtype) | Defines the Android SafetyNet Device Attestation requirement for a managed app to work. Possible values are: `none`, `basicIntegrity`, `basicIntegrityAndDeviceCertification`. |
| appActionIfAndroidSafetyNetDeviceAttestationFailed | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either warn or block, if the specified Android SafetyNet Attestation requirement fails. Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| requiredAndroidSafetyNetAppsVerificationType | [androidManagedAppSafetyNetAppsVerificationType](resources/intune-mam-androidmanagedappsafetynetappsverificationtype) | Defines the Android SafetyNet Apps Verification requirement for a managed app to work. Possible values are: `none`, `enabled`. |
| appActionIfAndroidSafetyNetAppsVerificationFailed | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either warn or block, if the specified Android App Verification requirement fails. Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| customBrowserProtocol | String | A custom browser protocol to open weblink on iOS. (iOS only) |
| customBrowserPackageId | String | Unique identifier of a custom browser to open weblink on Android. (Android only) |
| customBrowserDisplayName | String | Friendly name of the preferred custom browser to open weblink on Android. (Android only) |
| minimumRequiredCompanyPortalVersion | String | Minimum version of the Company portal that must be installed on the device or app access will be blocked |
| minimumWarningCompanyPortalVersion | String | Minimum version of the Company portal that must be installed on the device or the user will receive a warning |
| minimumWipeCompanyPortalVersion | String | Minimum version of the Company portal that must be installed on the device or the company data on the app will be wiped |
| allowedAndroidDeviceModels | String collection | List of device models allowed, as a string, for the managed app to work. (Android Only) |
| appActionIfAndroidDeviceModelNotAllowed | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or wipe, if the specified device model is not allowed. (Android Only). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| customDialerAppProtocol | String | Protocol of a custom dialer app to click-to-open a phone number on iOS, for example, skype:. |
| customDialerAppPackageId | String | PackageId of a custom dialer app to click-to-open a phone number on Android. |
| customDialerAppDisplayName | String | Friendly name of a custom dialer app to click-to-open a phone number on Android. |
| biometricAuthenticationBlocked | Boolean | Indicates whether use of the biometric authentication is allowed in place of a pin if PinRequired is set to True. (Android Only) |
| requiredAndroidSafetyNetEvaluationType | [androidManagedAppSafetyNetEvaluationType](resources/intune-mam-androidmanagedappsafetynetevaluationtype) | Defines the Android SafetyNet evaluation type requirement for a managed app to work. (Android Only). Possible values are: `basic`, `hardwareBacked`. |
| blockAfterCompanyPortalUpdateDeferralInDays | Int32 | Maximum number of days Company Portal update can be deferred on the device or app access will be blocked. |
| warnAfterCompanyPortalUpdateDeferralInDays | Int32 | Maximum number of days Company Portal update can be deferred on the device or the user will receive the warning |
| wipeAfterCompanyPortalUpdateDeferralInDays | Int32 | Maximum number of days Company Portal update can be deferred on the device or the company data on the app will be wiped |
| deviceLockRequired | Boolean | Defines if any kind of lock must be required on device. (android only) |
| appActionIfDeviceLockNotSet | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either warn, block or wipe, if the screen lock is required on device but is not set. (android only). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| connectToVpnOnLaunch | Boolean | Whether the app should connect to the configured VPN on launch (Android only). |
| appActionIfDevicePasscodeComplexityLessThanLow | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | If the device does not have a passcode of low complexity or higher, trigger the stored action. Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| appActionIfAccountIsClockedOut | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | Defines a managed app behavior, either block or warn, if the user is clocked out (non-working time). Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| appActionIfDevicePasscodeComplexityLessThanMedium | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | If the device does not have a passcode of medium complexity or higher, trigger the stored action. Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| appActionIfDevicePasscodeComplexityLessThanHigh | [managedAppRemediationAction](resources/intune-mam-managedappremediationaction) | If the device does not have a passcode of high complexity or higher, trigger the stored action. Possible values are: `block`, `wipe`, `warn`, `blockWhenSettingIsSupported`. |
| requireClass3Biometrics | Boolean | Require user to apply Class 3 Biometrics on their Android device. |
| requirePinAfterBiometricChange | Boolean | A PIN prompt will override biometric prompts if class 3 biometrics are updated on the device. |
| fingerprintAndBiometricEnabled | Boolean | Indicate to the client to enable both biometrics and fingerprints for the app. |
| minimumWarningSdkVersion | String | Versions less than the specified version will result in warning message on the managed app from accessing company data. (iOS only) |
| messagingRedirectAppUrlScheme | String | When a specific app redirection is enforced by protectedMessagingRedirectAppType in an App Protection Policy, this value defines the app url redirect schemes which are allowed to be used. |
| messagingRedirectAppDisplayName | String | When a specific app redirection is enforced by protectedMessagingRedirectAppType in an App Protection Policy, this value defines the app name which are allowed to be used. |
| messagingRedirectAppPackageId | String | When a specific app redirection is enforced by protectedMessagingRedirectAppType in an App Protection Policy, this value defines the app package ids which are allowed to be used. |

## Response

If successful, this method returns a `200 OK` response code and an updated [defaultManagedAppProtection](resources/intune-mam-defaultmanagedappprotection) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/defaultManagedAppProtections/{defaultManagedAppProtectionId}
Content-type: application/json
Content-length: 6236

{
  "@odata.type": "#microsoft.graph.defaultManagedAppProtection",
  "displayName": "Display Name value",
  "description": "Description value",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "version": "Version value",
  "periodOfflineBeforeAccessCheck": "-PT17.1357909S",
  "periodOnlineBeforeAccessCheck": "PT35.0018757S",
  "allowedInboundDataTransferSources": "managedApps",
  "allowedOutboundDataTransferDestinations": "managedApps",
  "organizationalCredentialsRequired": true,
  "allowedOutboundClipboardSharingLevel": "managedAppsWithPasteIn",
  "dataBackupBlocked": true,
  "deviceComplianceRequired": true,
  "managedBrowserToOpenLinksRequired": true,
  "saveAsBlocked": true,
  "periodOfflineBeforeWipeIsEnforced": "-PT3M22.1587532S",
  "pinRequired": true,
  "maximumPinRetries": 1,
  "simplePinBlocked": true,
  "minimumPinLength": 0,
  "pinCharacterSet": "alphanumericAndSymbol",
  "periodBeforePinReset": "PT3M29.6631862S",
  "allowedDataStorageLocations": [
    "sharePoint"
  ],
  "contactSyncBlocked": true,
  "printBlocked": true,
  "fingerprintBlocked": true,
  "disableAppPinIfDevicePinIsSet": true,
  "maximumRequiredOsVersion": "Maximum Required Os Version value",
  "maximumWarningOsVersion": "Maximum Warning Os Version value",
  "maximumWipeOsVersion": "Maximum Wipe Os Version value",
  "minimumRequiredOsVersion": "Minimum Required Os Version value",
  "minimumWarningOsVersion": "Minimum Warning Os Version value",
  "minimumRequiredAppVersion": "Minimum Required App Version value",
  "minimumWarningAppVersion": "Minimum Warning App Version value",
  "minimumWipeOsVersion": "Minimum Wipe Os Version value",
  "minimumWipeAppVersion": "Minimum Wipe App Version value",
  "appActionIfDeviceComplianceRequired": "wipe",
  "appActionIfMaximumPinRetriesExceeded": "wipe",
  "pinRequiredInsteadOfBiometricTimeout": "-PT3M9.8396734S",
  "allowedOutboundClipboardSharingExceptionLength": 14,
  "notificationRestriction": "blockOrganizationalData",
  "previousPinBlockCount": 5,
  "managedBrowser": "microsoftEdge",
  "maximumAllowedDeviceThreatLevel": "secured",
  "mobileThreatDefenseRemediationAction": "wipe",
  "mobileThreatDefensePartnerPriority": "thirdPartyPartnerOverDefender",
  "blockDataIngestionIntoOrganizationDocuments": true,
  "allowedDataIngestionLocations": [
    "sharePoint"
  ],
  "appActionIfUnableToAuthenticateUser": "wipe",
  "dialerRestrictionLevel": "managedApps",
  "gracePeriodToBlockAppsDuringOffClockHours": "PT2M4.5004762S",
  "protectedMessagingRedirectAppType": "anyManagedApp",
  "appDataEncryptionType": "afterDeviceRestart",
  "screenCaptureBlocked": true,
  "allowWidgetContentSync": true,
  "encryptAppData": true,
  "disableAppEncryptionIfDeviceEncryptionIsEnabled": true,
  "minimumRequiredSdkVersion": "Minimum Required Sdk Version value",
  "customSettings": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "deployedAppCount": 0,
  "minimumRequiredPatchVersion": "Minimum Required Patch Version value",
  "minimumWarningPatchVersion": "Minimum Warning Patch Version value",
  "exemptedAppProtocols": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "exemptedAppPackages": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "faceIdBlocked": true,
  "minimumWipeSdkVersion": "Minimum Wipe Sdk Version value",
  "minimumWipePatchVersion": "Minimum Wipe Patch Version value",
  "allowedIosDeviceModels": "Allowed Ios Device Models value",
  "appActionIfIosDeviceModelNotAllowed": "wipe",
  "allowedAndroidDeviceManufacturers": "Allowed Android Device Manufacturers value",
  "appActionIfAndroidDeviceManufacturerNotAllowed": "wipe",
  "thirdPartyKeyboardsBlocked": true,
  "filterOpenInToOnlyManagedApps": true,
  "disableProtectionOfManagedOutboundOpenInData": true,
  "protectInboundDataFromUnknownSources": true,
  "requiredAndroidSafetyNetDeviceAttestationType": "basicIntegrity",
  "appActionIfAndroidSafetyNetDeviceAttestationFailed": "wipe",
  "requiredAndroidSafetyNetAppsVerificationType": "enabled",
  "appActionIfAndroidSafetyNetAppsVerificationFailed": "wipe",
  "customBrowserProtocol": "Custom Browser Protocol value",
  "customBrowserPackageId": "Custom Browser Package Id value",
  "customBrowserDisplayName": "Custom Browser Display Name value",
  "minimumRequiredCompanyPortalVersion": "Minimum Required Company Portal Version value",
  "minimumWarningCompanyPortalVersion": "Minimum Warning Company Portal Version value",
  "minimumWipeCompanyPortalVersion": "Minimum Wipe Company Portal Version value",
  "allowedAndroidDeviceModels": [
    "Allowed Android Device Models value"
  ],
  "appActionIfAndroidDeviceModelNotAllowed": "wipe",
  "customDialerAppProtocol": "Custom Dialer App Protocol value",
  "customDialerAppPackageId": "Custom Dialer App Package Id value",
  "customDialerAppDisplayName": "Custom Dialer App Display Name value",
  "biometricAuthenticationBlocked": true,
  "requiredAndroidSafetyNetEvaluationType": "hardwareBacked",
  "blockAfterCompanyPortalUpdateDeferralInDays": 11,
  "warnAfterCompanyPortalUpdateDeferralInDays": 10,
  "wipeAfterCompanyPortalUpdateDeferralInDays": 10,
  "deviceLockRequired": true,
  "appActionIfDeviceLockNotSet": "wipe",
  "connectToVpnOnLaunch": true,
  "appActionIfDevicePasscodeComplexityLessThanLow": "wipe",
  "appActionIfAccountIsClockedOut": "wipe",
  "appActionIfDevicePasscodeComplexityLessThanMedium": "wipe",
  "appActionIfDevicePasscodeComplexityLessThanHigh": "wipe",
  "requireClass3Biometrics": true,
  "requirePinAfterBiometricChange": true,
  "fingerprintAndBiometricEnabled": true,
  "minimumWarningSdkVersion": "Minimum Warning Sdk Version value",
  "messagingRedirectAppUrlScheme": "Messaging Redirect App Url Scheme value",
  "messagingRedirectAppDisplayName": "Messaging Redirect App Display Name value",
  "messagingRedirectAppPackageId": "Messaging Redirect App Package Id value"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 6408

{
  "@odata.type": "#microsoft.graph.defaultManagedAppProtection",
  "displayName": "Display Name value",
  "description": "Description value",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "id": "77064c51-4c51-7706-514c-0677514c0677",
  "version": "Version value",
  "periodOfflineBeforeAccessCheck": "-PT17.1357909S",
  "periodOnlineBeforeAccessCheck": "PT35.0018757S",
  "allowedInboundDataTransferSources": "managedApps",
  "allowedOutboundDataTransferDestinations": "managedApps",
  "organizationalCredentialsRequired": true,
  "allowedOutboundClipboardSharingLevel": "managedAppsWithPasteIn",
  "dataBackupBlocked": true,
  "deviceComplianceRequired": true,
  "managedBrowserToOpenLinksRequired": true,
  "saveAsBlocked": true,
  "periodOfflineBeforeWipeIsEnforced": "-PT3M22.1587532S",
  "pinRequired": true,
  "maximumPinRetries": 1,
  "simplePinBlocked": true,
  "minimumPinLength": 0,
  "pinCharacterSet": "alphanumericAndSymbol",
  "periodBeforePinReset": "PT3M29.6631862S",
  "allowedDataStorageLocations": [
    "sharePoint"
  ],
  "contactSyncBlocked": true,
  "printBlocked": true,
  "fingerprintBlocked": true,
  "disableAppPinIfDevicePinIsSet": true,
  "maximumRequiredOsVersion": "Maximum Required Os Version value",
  "maximumWarningOsVersion": "Maximum Warning Os Version value",
  "maximumWipeOsVersion": "Maximum Wipe Os Version value",
  "minimumRequiredOsVersion": "Minimum Required Os Version value",
  "minimumWarningOsVersion": "Minimum Warning Os Version value",
  "minimumRequiredAppVersion": "Minimum Required App Version value",
  "minimumWarningAppVersion": "Minimum Warning App Version value",
  "minimumWipeOsVersion": "Minimum Wipe Os Version value",
  "minimumWipeAppVersion": "Minimum Wipe App Version value",
  "appActionIfDeviceComplianceRequired": "wipe",
  "appActionIfMaximumPinRetriesExceeded": "wipe",
  "pinRequiredInsteadOfBiometricTimeout": "-PT3M9.8396734S",
  "allowedOutboundClipboardSharingExceptionLength": 14,
  "notificationRestriction": "blockOrganizationalData",
  "previousPinBlockCount": 5,
  "managedBrowser": "microsoftEdge",
  "maximumAllowedDeviceThreatLevel": "secured",
  "mobileThreatDefenseRemediationAction": "wipe",
  "mobileThreatDefensePartnerPriority": "thirdPartyPartnerOverDefender",
  "blockDataIngestionIntoOrganizationDocuments": true,
  "allowedDataIngestionLocations": [
    "sharePoint"
  ],
  "appActionIfUnableToAuthenticateUser": "wipe",
  "dialerRestrictionLevel": "managedApps",
  "gracePeriodToBlockAppsDuringOffClockHours": "PT2M4.5004762S",
  "protectedMessagingRedirectAppType": "anyManagedApp",
  "appDataEncryptionType": "afterDeviceRestart",
  "screenCaptureBlocked": true,
  "allowWidgetContentSync": true,
  "encryptAppData": true,
  "disableAppEncryptionIfDeviceEncryptionIsEnabled": true,
  "minimumRequiredSdkVersion": "Minimum Required Sdk Version value",
  "customSettings": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "deployedAppCount": 0,
  "minimumRequiredPatchVersion": "Minimum Required Patch Version value",
  "minimumWarningPatchVersion": "Minimum Warning Patch Version value",
  "exemptedAppProtocols": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "exemptedAppPackages": [
    {
      "@odata.type": "microsoft.graph.keyValuePair",
      "name": "Name value",
      "value": "Value value"
    }
  ],
  "faceIdBlocked": true,
  "minimumWipeSdkVersion": "Minimum Wipe Sdk Version value",
  "minimumWipePatchVersion": "Minimum Wipe Patch Version value",
  "allowedIosDeviceModels": "Allowed Ios Device Models value",
  "appActionIfIosDeviceModelNotAllowed": "wipe",
  "allowedAndroidDeviceManufacturers": "Allowed Android Device Manufacturers value",
  "appActionIfAndroidDeviceManufacturerNotAllowed": "wipe",
  "thirdPartyKeyboardsBlocked": true,
  "filterOpenInToOnlyManagedApps": true,
  "disableProtectionOfManagedOutboundOpenInData": true,
  "protectInboundDataFromUnknownSources": true,
  "requiredAndroidSafetyNetDeviceAttestationType": "basicIntegrity",
  "appActionIfAndroidSafetyNetDeviceAttestationFailed": "wipe",
  "requiredAndroidSafetyNetAppsVerificationType": "enabled",
  "appActionIfAndroidSafetyNetAppsVerificationFailed": "wipe",
  "customBrowserProtocol": "Custom Browser Protocol value",
  "customBrowserPackageId": "Custom Browser Package Id value",
  "customBrowserDisplayName": "Custom Browser Display Name value",
  "minimumRequiredCompanyPortalVersion": "Minimum Required Company Portal Version value",
  "minimumWarningCompanyPortalVersion": "Minimum Warning Company Portal Version value",
  "minimumWipeCompanyPortalVersion": "Minimum Wipe Company Portal Version value",
  "allowedAndroidDeviceModels": [
    "Allowed Android Device Models value"
  ],
  "appActionIfAndroidDeviceModelNotAllowed": "wipe",
  "customDialerAppProtocol": "Custom Dialer App Protocol value",
  "customDialerAppPackageId": "Custom Dialer App Package Id value",
  "customDialerAppDisplayName": "Custom Dialer App Display Name value",
  "biometricAuthenticationBlocked": true,
  "requiredAndroidSafetyNetEvaluationType": "hardwareBacked",
  "blockAfterCompanyPortalUpdateDeferralInDays": 11,
  "warnAfterCompanyPortalUpdateDeferralInDays": 10,
  "wipeAfterCompanyPortalUpdateDeferralInDays": 10,
  "deviceLockRequired": true,
  "appActionIfDeviceLockNotSet": "wipe",
  "connectToVpnOnLaunch": true,
  "appActionIfDevicePasscodeComplexityLessThanLow": "wipe",
  "appActionIfAccountIsClockedOut": "wipe",
  "appActionIfDevicePasscodeComplexityLessThanMedium": "wipe",
  "appActionIfDevicePasscodeComplexityLessThanHigh": "wipe",
  "requireClass3Biometrics": true,
  "requirePinAfterBiometricChange": true,
  "fingerprintAndBiometricEnabled": true,
  "minimumWarningSdkVersion": "Minimum Warning Sdk Version value",
  "messagingRedirectAppUrlScheme": "Messaging Redirect App Url Scheme value",
  "messagingRedirectAppDisplayName": "Messaging Redirect App Display Name value",
  "messagingRedirectAppPackageId": "Messaging Redirect App Package Id value"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/intune-mam-defaultmanagedappprotection-update?view=graph-rest-1.0&accept=text/markdown)
