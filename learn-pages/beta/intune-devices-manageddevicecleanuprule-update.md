---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-17T00:37:00.0000000Z
git_commit_id: 8b52aa93c9c8d9618282f2219f9d0220adfbc038
---

# Update managedDeviceCleanupRule - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [managedDeviceCleanupRule](resources/intune-devices-manageddevicecleanuprule) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementManagedDevices.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementManagedDevices.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceManagement/managedDeviceCleanupRules/{managedDeviceCleanupRuleId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [managedDeviceCleanupRule](resources/intune-devices-manageddevicecleanuprule) object.

The following table shows the properties that are required when you create the [managedDeviceCleanupRule](resources/intune-devices-manageddevicecleanuprule).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Indicates the identifier of the device cleanup rule. This id is assigned at the time when the device cleanup rule is created. Read-only. |
| displayName | String | Indicates the display name of the device cleanup rule. |
| description | String | Indicates the description for the device clean up rule. |
| deviceCleanupRulePlatformType | [deviceCleanupRulePlatformType](resources/intune-devices-devicecleanupruleplatformtype) | Indicates the managed device platform for which the admin wants to create the device clean up rule. Possible values are: `all`, `androidAOSP`, `androidDeviceAdministrator`, `androidDedicatedAndFullyManagedCorporateOwnedWorkProfile`, `chromeOS`, `androidPersonallyOwnedWorkProfile`, `ios`, `macOS`, `windows`, `windowsHolographic`, `unknownFutureValue`, `visionOS`, `tvOS`. |
| lastModifiedDateTime | DateTimeOffset | Indicates the date and time when the device cleanup rule was last modified. This property is read-only. |
| deviceInactivityBeforeRetirementInDays | Int32 | Indicates the number of days when the device has not contacted Intune. Valid values 0 to 2147483647 |

## Response

If successful, this method returns a `200 OK` response code and an updated [managedDeviceCleanupRule](resources/intune-devices-manageddevicecleanuprule) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/managedDeviceCleanupRules/{managedDeviceCleanupRuleId}
Content-type: application/json
Content-length: 244

{
  "@odata.type": "#microsoft.graph.managedDeviceCleanupRule",
  "displayName": "Display Name value",
  "description": "Description value",
  "deviceCleanupRulePlatformType": "androidAOSP",
  "deviceInactivityBeforeRetirementInDays": 6
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 357

{
  "@odata.type": "#microsoft.graph.managedDeviceCleanupRule",
  "id": "9cf0dda2-dda2-9cf0-a2dd-f09ca2ddf09c",
  "displayName": "Display Name value",
  "description": "Description value",
  "deviceCleanupRulePlatformType": "androidAOSP",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "deviceInactivityBeforeRetirementInDays": 6
}
```