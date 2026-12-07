---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Create deviceEnrollmentLimitConfiguration - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Create a new [deviceEnrollmentLimitConfiguration](resources/intune-onboarding-deviceenrollmentlimitconfiguration) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementServiceConfig.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementServiceConfig.ReadWrite.All |

## HTTP Request

```http
POST /deviceManagement/deviceEnrollmentConfigurations
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the deviceEnrollmentLimitConfiguration object.

The following table shows the properties that are required when you create the deviceEnrollmentLimitConfiguration.

| Property | Type | Description |
| --- | --- | --- |
| id | String | Unique Identifier for the account Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| displayName | String | The display name of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| description | String | The description of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| priority | Int32 | Priority is used when a user exists in multiple groups that are assigned enrollment configuration. Users are subject only to the configuration with the lowest priority value. Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| createdDateTime | DateTimeOffset | Created date time in UTC of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| lastModifiedDateTime | DateTimeOffset | Last modified date time in UTC of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| version | Int32 | The version of the device enrollment configuration Inherited from [deviceEnrollmentConfiguration](resources/intune-onboarding-deviceenrollmentconfiguration) |
| limit | Int32 | The maximum number of devices that a user can enroll |

## Response

If successful, this method returns a `201 Created` response code and a [deviceEnrollmentLimitConfiguration](resources/intune-onboarding-deviceenrollmentlimitconfiguration) object in the response body.

## Example

### Request

Here is an example of the request.

```http
POST https://graph.microsoft.com/v1.0/deviceManagement/deviceEnrollmentConfigurations
Content-type: application/json
Content-length: 205

{
  "@odata.type": "#microsoft.graph.deviceEnrollmentLimitConfiguration",
  "displayName": "Display Name value",
  "description": "Description value",
  "priority": 8,
  "version": 7,
  "limit": 5
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 377

{
  "@odata.type": "#microsoft.graph.deviceEnrollmentLimitConfiguration",
  "id": "4f8c4e4c-4e4c-4f8c-4c4e-8c4f4c4e8c4f",
  "displayName": "Display Name value",
  "description": "Description value",
  "priority": 8,
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "version": 7,
  "limit": 5
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-onboarding-deviceenrollmentlimitconfiguration-create?view=graph-rest-beta&accept=text/markdown)
