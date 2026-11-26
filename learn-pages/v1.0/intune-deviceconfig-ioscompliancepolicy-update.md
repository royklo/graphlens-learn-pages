---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update iosCompliancePolicy - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [iosCompliancePolicy](resources/intune-deviceconfig-ioscompliancepolicy) object.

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

In the request body, supply a JSON representation for the [iosCompliancePolicy](resources/intune-deviceconfig-ioscompliancepolicy) object.

The following table shows the properties that are required when you create the [iosCompliancePolicy](resources/intune-deviceconfig-ioscompliancepolicy).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| createdDateTime | DateTimeOffset | DateTime the object was created. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| description | String | Admin provided description of the Device Configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| lastModifiedDateTime | DateTimeOffset | DateTime the object was last modified. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| displayName | String | Admin provided name of the device configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| version | Int32 | Version of the device configuration. Inherited from [deviceCompliancePolicy](resources/intune-deviceconfig-devicecompliancepolicy) |
| passcodeBlockSimple | Boolean | Indicates whether or not to block simple passcodes. |
| passcodeExpirationDays | Int32 | Number of days before the passcode expires. Valid values 1 to 65535 |
| passcodeMinimumLength | Int32 | Minimum length of passcode. Valid values 4 to 14 |
| passcodeMinutesOfInactivityBeforeLock | Int32 | Minutes of inactivity before a passcode is required. |
| passcodePreviousPasscodeBlockCount | Int32 | Number of previous passcodes to block. Valid values 1 to 24 |
| passcodeMinimumCharacterSetCount | Int32 | The number of character sets required in the password. |
| passcodeRequiredType | [requiredPasswordType](resources/intune-deviceconfig-requiredpasswordtype) | The required passcode type. The possible values are: `deviceDefault`, `alphanumeric`, `numeric`. |
| passcodeRequired | Boolean | Indicates whether or not to require a passcode. |
| osMinimumVersion | String | Minimum IOS version. |
| osMaximumVersion | String | Maximum IOS version. |
| securityBlockJailbrokenDevices | Boolean | Indicates the device should not be jailbroken. When TRUE, if the device is detected as jailbroken it will be reported non-compliant. When FALSE, the device is not reported as non-compliant regardless of device jailbroken state. Default is FALSE. |
| deviceThreatProtectionEnabled | Boolean | Require that devices have enabled device threat protection . |
| deviceThreatProtectionRequiredSecurityLevel | [deviceThreatProtectionLevel](resources/intune-deviceconfig-devicethreatprotectionlevel) | Require Mobile Threat Protection minimum risk level to report noncompliance. The possible values are: `unavailable`, `secured`, `low`, `medium`, `high`, `notSet`. |
| managedEmailProfileRequired | Boolean | Indicates whether or not to require a managed email profile. |

## Response

If successful, this method returns a `200 OK` response code and an updated [iosCompliancePolicy](resources/intune-deviceconfig-ioscompliancepolicy) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceManagement/deviceCompliancePolicies/{deviceCompliancePolicyId}
Content-type: application/json
Content-length: 745

{
  "@odata.type": "#microsoft.graph.iosCompliancePolicy",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "passcodeBlockSimple": true,
  "passcodeExpirationDays": 6,
  "passcodeMinimumLength": 5,
  "passcodeMinutesOfInactivityBeforeLock": 5,
  "passcodePreviousPasscodeBlockCount": 2,
  "passcodeMinimumCharacterSetCount": 0,
  "passcodeRequiredType": "alphanumeric",
  "passcodeRequired": true,
  "osMinimumVersion": "Os Minimum Version value",
  "osMaximumVersion": "Os Maximum Version value",
  "securityBlockJailbrokenDevices": true,
  "deviceThreatProtectionEnabled": true,
  "deviceThreatProtectionRequiredSecurityLevel": "secured",
  "managedEmailProfileRequired": true
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 917

{
  "@odata.type": "#microsoft.graph.iosCompliancePolicy",
  "id": "4f501351-1351-4f50-5113-504f5113504f",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "description": "Description value",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "displayName": "Display Name value",
  "version": 7,
  "passcodeBlockSimple": true,
  "passcodeExpirationDays": 6,
  "passcodeMinimumLength": 5,
  "passcodeMinutesOfInactivityBeforeLock": 5,
  "passcodePreviousPasscodeBlockCount": 2,
  "passcodeMinimumCharacterSetCount": 0,
  "passcodeRequiredType": "alphanumeric",
  "passcodeRequired": true,
  "osMinimumVersion": "Os Minimum Version value",
  "osMaximumVersion": "Os Maximum Version value",
  "securityBlockJailbrokenDevices": true,
  "deviceThreatProtectionEnabled": true,
  "deviceThreatProtectionRequiredSecurityLevel": "secured",
  "managedEmailProfileRequired": true
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-deviceconfig-ioscompliancepolicy-update?view=graph-rest-beta&accept=text/markdown)
