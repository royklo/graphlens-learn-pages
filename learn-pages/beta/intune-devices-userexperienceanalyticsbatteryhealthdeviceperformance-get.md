---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-17T00:37:00.0000000Z
git_commit_id: 8b52aa93c9c8d9618282f2219f9d0220adfbc038
---

# Get userExperienceAnalyticsBatteryHealthDevicePerformance - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Read properties and relationships of the [userExperienceAnalyticsBatteryHealthDevicePerformance](resources/intune-devices-userexperienceanalyticsbatteryhealthdeviceperformance) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementManagedDevices.Read.All, DeviceManagementManagedDevices.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementManagedDevices.Read.All, DeviceManagementManagedDevices.ReadWrite.All |

## HTTP Request

```http
GET /deviceManagement/userExperienceAnalyticsBatteryHealthDevicePerformance/{userExperienceAnalyticsBatteryHealthDevicePerformanceId}
```

## Optional query parameters

This method supports the [OData Query Parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

Do not supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and [userExperienceAnalyticsBatteryHealthDevicePerformance](resources/intune-devices-userexperienceanalyticsbatteryhealthdeviceperformance) object in the response body.

## Example

### Request

Here is an example of the request.

```http
GET https://graph.microsoft.com/beta/deviceManagement/userExperienceAnalyticsBatteryHealthDevicePerformance/{userExperienceAnalyticsBatteryHealthDevicePerformanceId}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1000

{
  "value": {
    "@odata.type": "#microsoft.graph.userExperienceAnalyticsBatteryHealthDevicePerformance",
    "id": "c8b9e0fd-e0fd-c8b9-fde0-b9c8fde0b9c8",
    "deviceId": "Device Id value",
    "deviceName": "Device Name value",
    "model": "Model value",
    "manufacturer": "Manufacturer value",
    "deviceModelName": "Device Model Name value",
    "deviceManufacturerName": "Device Manufacturer Name value",
    "maxCapacityPercentage": 5,
    "estimatedRuntimeInMinutes": 9,
    "batteryAgeInDays": 0,
    "fullBatteryDrainCount": 5,
    "deviceBatteryCount": 2,
    "deviceBatteriesDetails": [
      {
        "@odata.type": "microsoft.graph.userExperienceAnalyticsDeviceBatteryDetail",
        "batteryId": "Battery Id value",
        "maxCapacityPercentage": 5,
        "fullBatteryDrainCount": 5
      }
    ],
    "deviceBatteryTags": [
      "Device Battery Tags value"
    ],
    "deviceBatteryHealthScore": 8,
    "healthStatus": "insufficientData"
  }
}
```