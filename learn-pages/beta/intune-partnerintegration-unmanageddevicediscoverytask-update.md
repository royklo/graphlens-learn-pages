---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update unmanagedDeviceDiscoveryTask - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [unmanagedDeviceDiscoveryTask](resources/intune-partnerintegration-unmanageddevicediscoverytask) object.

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
PATCH /deviceAppManagement/deviceAppManagementTasks/{deviceAppManagementTaskId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [unmanagedDeviceDiscoveryTask](resources/intune-partnerintegration-unmanageddevicediscoverytask) object.

The following table shows the properties that are required when you create the [unmanagedDeviceDiscoveryTask](resources/intune-partnerintegration-unmanageddevicediscoverytask).

| Property | Type | Description |
| --- | --- | --- |
| id | String | The entity key. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| displayName | String | The name. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| description | String | The description. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| createdDateTime | DateTimeOffset | The created date. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| dueDateTime | DateTimeOffset | The due date. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| category | [deviceAppManagementTaskCategory](resources/intune-partnerintegration-deviceappmanagementtaskcategory) | The category. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask). Possible values are: `unknown`, `advancedThreatProtection`. |
| priority | [deviceAppManagementTaskPriority](resources/intune-partnerintegration-deviceappmanagementtaskpriority) | The priority. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask). Possible values are: `none`, `high`, `low`. |
| creator | String | The email address of the creator. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| creatorNotes | String | Notes from the creator. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| assignedTo | String | The name or email of the admin this task is assigned to. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask) |
| status | [deviceAppManagementTaskStatus](resources/intune-partnerintegration-deviceappmanagementtaskstatus) | The status. Inherited from [deviceAppManagementTask](resources/intune-partnerintegration-deviceappmanagementtask). Possible values are: `unknown`, `pending`, `active`, `completed`, `rejected`. |
| unmanagedDevices | [unmanagedDevice](resources/intune-partnerintegration-unmanageddevice) collection | Unmanaged devices discovered in the network. |

## Response

If successful, this method returns a `200 OK` response code and an updated [unmanagedDeviceDiscoveryTask](resources/intune-partnerintegration-unmanageddevicediscoverytask) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/deviceAppManagementTasks/{deviceAppManagementTaskId}
Content-type: application/json
Content-length: 961

{
  "@odata.type": "#microsoft.graph.unmanagedDeviceDiscoveryTask",
  "displayName": "Display Name value",
  "description": "Description value",
  "dueDateTime": "2017-01-01T00:02:18.1994089-08:00",
  "category": "advancedThreatProtection",
  "priority": "high",
  "creator": "Creator value",
  "creatorNotes": "Creator Notes value",
  "assignedTo": "Assigned To value",
  "status": "pending",
  "unmanagedDevices": [
    {
      "@odata.type": "microsoft.graph.unmanagedDevice",
      "os": "Os value",
      "osVersion": "Os Version value",
      "ipAddress": "Ip Address value",
      "deviceName": "Device Name value",
      "macAddress": "Mac Address value",
      "domain": "Domain value",
      "manufacturer": "Manufacturer value",
      "model": "Model value",
      "location": "Location value",
      "lastLoggedOnUser": "Last Logged On User value",
      "lastSeenDateTime": "2017-01-01T00:02:00.1006212-08:00"
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1069

{
  "@odata.type": "#microsoft.graph.unmanagedDeviceDiscoveryTask",
  "id": "6caa2ba0-2ba0-6caa-a02b-aa6ca02baa6c",
  "displayName": "Display Name value",
  "description": "Description value",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "dueDateTime": "2017-01-01T00:02:18.1994089-08:00",
  "category": "advancedThreatProtection",
  "priority": "high",
  "creator": "Creator value",
  "creatorNotes": "Creator Notes value",
  "assignedTo": "Assigned To value",
  "status": "pending",
  "unmanagedDevices": [
    {
      "@odata.type": "microsoft.graph.unmanagedDevice",
      "os": "Os value",
      "osVersion": "Os Version value",
      "ipAddress": "Ip Address value",
      "deviceName": "Device Name value",
      "macAddress": "Mac Address value",
      "domain": "Domain value",
      "manufacturer": "Manufacturer value",
      "model": "Model value",
      "location": "Location value",
      "lastLoggedOnUser": "Last Logged On User value",
      "lastSeenDateTime": "2017-01-01T00:02:00.1006212-08:00"
    }
  ]
}
```