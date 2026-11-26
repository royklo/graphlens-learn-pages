---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update windows10CompliancePolicy - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [windows10CompliancePolicy](resources/intune-deviceconfig-windows10compliancepolicy) object.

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
PATCH /deviceManagement/deviceCompliancePolicies/{deviceCompliancePolicyId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [windows10CompliancePolicy](resources/intune-deviceconfig-windows10compliancepolicy) object.

The following table shows the properties that are required when you create the [windows10CompliancePolicy](resources/intune-deviceconfig-windows10compliancepolicy).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| createdDateTime | DateTimeOffset | DateTime the object was created. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| description | String | Admin provided description of the Device Configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| lastModifiedDateTime | DateTimeOffset | DateTime the object was last modified. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| displayName | String | Admin provided name of the device configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| version | Int32 | Version of the device configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| passwordRequired | Boolean | Require a password to unlock Windows device. |
| passwordBlockSimple | Boolean | Indicates whether or not to block simple password. |
| passwordRequiredToUnlockFromIdle | Boolean | Require a password to unlock an idle device. |
| passwordMinutesOfInactivityBeforeLock | Int32 | Minutes of inactivity before a password is required. |
| passwordExpirationDays | Int32 | The password expiration in days. |
| passwordMinimumLength | Int32 | The minimum password length. |
| passwordMinimumCharacterSetCount | Int32 | The number of character sets required in the password. |
| passwordRequiredType | [requiredPasswordType](resources/intune-deviceconfig-requiredpasswordtype) | The required password type. The possible values are: `deviceDefault`, `alphanumeric`, `numeric`. |
| passwordPreviousPasswordBlockCount | Int32 | The number of previous passwords to prevent re-use of. |
| requireHealthyDeviceReport | Boolean | Require devices to be reported as healthy by Windows Device Health Attestation. |
| osMinimumVersion | String | Minimum Windows 10 version. |
| osMaximumVersion | String | Maximum Windows 10 version. |
| mobileOsMinimumVersion | String | Minimum Windows Phone version. |
| mobileOsMaximumVersion | String | Maximum Windows Phone version. |
| earlyLaunchAntiMalwareDriverEnabled | Boolean | Require devices to be reported as healthy by Windows Device Health Attestation - early launch antimalware driver is enabled. |
| bitLockerEnabled | Boolean | Require devices to be reported healthy by Windows Device Health Attestation - bit locker is enabled |
| secureBootEnabled | Boolean | Require devices to be reported as healthy by Windows Device Health Attestation - secure boot is enabled. |
| codeIntegrityEnabled | Boolean | Require devices to be reported as healthy by Windows Device Health Attestation. |
| storageRequireEncryption | Boolean | Require encryption on windows devices. |

## Response

If successful, this method returns a `200 OK` response code and an updated [windows10CompliancePolicy](resources/intune-deviceconfig-windows10compliancepolicy) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceManagement/deviceCompliancePolicies/{deviceCompliancePolicyId}
Content-type: application/json
Content-length: 954

{
  "@odata.type": "#microsoft.graph.windows10CompliancePolicy",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "passwordRequired": true,
  "passwordBlockSimple": true,
  "passwordRequiredToUnlockFromIdle": true,
  "passwordMinutesOfInactivityBeforeLock": 5,
  "passwordExpirationDays": 6,
  "passwordMinimumLength": 5,
  "passwordMinimumCharacterSetCount": 0,
  "passwordRequiredType": "alphanumeric",
  "passwordPreviousPasswordBlockCount": 2,
  "requireHealthyDeviceReport": true,
  "osMinimumVersion": "Os Minimum Version value",
  "osMaximumVersion": "Os Maximum Version value",
  "mobileOsMinimumVersion": "Mobile Os Minimum Version value",
  "mobileOsMaximumVersion": "Mobile Os Maximum Version value",
  "earlyLaunchAntiMalwareDriverEnabled": true,
  "bitLockerEnabled": true,
  "secureBootEnabled": true,
  "codeIntegrityEnabled": true,
  "storageRequireEncryption": true
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1126

{
  "@odata.type": "#microsoft.graph.windows10CompliancePolicy",
  "id": "2919ae62-ae62-2919-62ae-192962ae1929",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "description": "Description value",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "displayName": "Display Name value",
  "version": 7,
  "passwordRequired": true,
  "passwordBlockSimple": true,
  "passwordRequiredToUnlockFromIdle": true,
  "passwordMinutesOfInactivityBeforeLock": 5,
  "passwordExpirationDays": 6,
  "passwordMinimumLength": 5,
  "passwordMinimumCharacterSetCount": 0,
  "passwordRequiredType": "alphanumeric",
  "passwordPreviousPasswordBlockCount": 2,
  "requireHealthyDeviceReport": true,
  "osMinimumVersion": "Os Minimum Version value",
  "osMaximumVersion": "Os Maximum Version value",
  "mobileOsMinimumVersion": "Mobile Os Minimum Version value",
  "mobileOsMaximumVersion": "Mobile Os Maximum Version value",
  "earlyLaunchAntiMalwareDriverEnabled": true,
  "bitLockerEnabled": true,
  "secureBootEnabled": true,
  "codeIntegrityEnabled": true,
  "storageRequireEncryption": true
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-deviceconfig-windows10compliancepolicy-update?view=graph-rest-beta&accept=text/markdown)
