---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update importedDeviceIdentityResult - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [importedDeviceIdentityResult](resources/intune-enrollment-importeddeviceidentityresult) object.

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
PATCH /deviceManagement/importedDeviceIdentities/{importedDeviceIdentityId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [importedDeviceIdentityResult](resources/intune-enrollment-importeddeviceidentityresult) object.

The following table shows the properties that are required when you create the [importedDeviceIdentityResult](resources/intune-enrollment-importeddeviceidentityresult).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Id of the imported device identity Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| importedDeviceIdentifier | String | Imported Device Identifier Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| importedDeviceIdentityType | [importedDeviceIdentityType](resources/intune-enrollment-importeddeviceidentitytype) | Type of Imported Device Identity Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity). Possible values are: `unknown`, `imei`, `serialNumber`, `manufacturerModelSerial`. |
| lastModifiedDateTime | DateTimeOffset | Last Modified DateTime of the description Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| createdDateTime | DateTimeOffset | Created Date Time of the device Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| lastContactedDateTime | DateTimeOffset | Last Contacted Date Time of the device Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| description | String | The description of the device Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity) |
| enrollmentState | [enrollmentState](resources/intune-shared-enrollmentstate) | The state of the device in Intune Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity). Possible values are: `unknown`, `enrolled`, `pendingReset`, `failed`, `notContacted`, `blocked`. |
| platform | [platform](resources/intune-enrollment-platform) | The platform of the Device. Inherited from [importedDeviceIdentity](resources/intune-enrollment-importeddeviceidentity). Possible values are: `unknown`, `ios`, `android`, `windows`, `windowsMobile`, `macOS`, `visionOS`, `tvos`, `unknownFutureValue`. |
| status | Boolean | Status of imported device identity |

## Response

If successful, this method returns a `200 OK` response code and an updated [importedDeviceIdentityResult](resources/intune-enrollment-importeddeviceidentityresult) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/importedDeviceIdentities/{importedDeviceIdentityId}
Content-type: application/json
Content-length: 357

{
  "@odata.type": "#microsoft.graph.importedDeviceIdentityResult",
  "importedDeviceIdentifier": "Imported Device Identifier value",
  "importedDeviceIdentityType": "imei",
  "lastContactedDateTime": "2016-12-31T23:58:44.2908994-08:00",
  "description": "Description value",
  "enrollmentState": "enrolled",
  "platform": "ios",
  "status": true
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 529

{
  "@odata.type": "#microsoft.graph.importedDeviceIdentityResult",
  "id": "9dfd3690-3690-9dfd-9036-fd9d9036fd9d",
  "importedDeviceIdentifier": "Imported Device Identifier value",
  "importedDeviceIdentityType": "imei",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastContactedDateTime": "2016-12-31T23:58:44.2908994-08:00",
  "description": "Description value",
  "enrollmentState": "enrolled",
  "platform": "ios",
  "status": true
}
```