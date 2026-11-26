---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update payloadCompatibleAssignmentFilter - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [payloadCompatibleAssignmentFilter](resources/intune-policyset-payloadcompatibleassignmentfilter) object.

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
PATCH /deviceManagement/assignmentFilters/{deviceAndAppManagementAssignmentFilterId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [payloadCompatibleAssignmentFilter](resources/intune-policyset-payloadcompatibleassignmentfilter) object.

The following table shows the properties that are required when you create the [payloadCompatibleAssignmentFilter](resources/intune-policyset-payloadcompatibleassignmentfilter).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the Assignment Filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| createdDateTime | DateTimeOffset | The creation time of the assignment filter. The value cannot be modified and is automatically populated during new assignment filter process. The timestamp type represents date and time information using ISO 8601 format and is always in UTC time. For example, midnight UTC on Jan 1, 2014 would look like this: '2014-01-01T00:00:00Z'. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| lastModifiedDateTime | DateTimeOffset | Last modified time of the Assignment Filter. The timestamp type represents date and time information using ISO 8601 format and is always in UTC time. For example, midnight UTC on Jan 1, 2014 would look like this: '2014-01-01T00:00:00Z' Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| displayName | String | The name of the Assignment Filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| description | String | Optional description of the Assignment Filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| platform | [devicePlatformType](resources/intune-policyset-deviceplatformtype) | Indicates filter is applied to which flatform. Possible values are android,androidForWork,iOS,macOS,windowsPhone81,windows81AndLater,windows10AndLater,androidWorkProfile, unknown, androidAOSP, androidMobileApplicationManagement, iOSMobileApplicationManagement, windowsMobileApplicationManagement. Default filter will be applied to 'unknown'. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter). Possible values are: `android`, `androidForWork`, `iOS`, `macOS`, `windowsPhone81`, `windows81AndLater`, `windows10AndLater`, `androidWorkProfile`, `unknown`, `androidAOSP`, `androidMobileApplicationManagement`, `iOSMobileApplicationManagement`, `unknownFutureValue`, `windowsMobileApplicationManagement`. |
| rule | String | Rule definition of the assignment filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| roleScopeTags | String collection | Indicates role scope tags assigned for the assignment filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| payloads | [payloadByFilter](resources/intune-policyset-payloadbyfilter) collection | Indicates associated assignments for a specific filter. Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter) |
| assignmentFilterManagementType | [assignmentFilterManagementType](resources/intune-policyset-assignmentfiltermanagementtype) | Indicates filter is applied to either 'devices' or 'apps' management type. Possible values are devices, apps. Default filter will be applied to 'devices' Inherited from [deviceAndAppManagementAssignmentFilter](resources/intune-policyset-deviceandappmanagementassignmentfilter). Possible values are: `devices`, `apps`, `unknownFutureValue`. |
| payloadType | [assignmentFilterPayloadType](resources/intune-policyset-assignmentfilterpayloadtype) | PayloadType of the Assignment Filter. Possible values are: `notSet`, `enrollmentRestrictions`. |

## Response

If successful, this method returns a `200 OK` response code and an updated [payloadCompatibleAssignmentFilter](resources/intune-policyset-payloadcompatibleassignmentfilter) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/assignmentFilters/{deviceAndAppManagementAssignmentFilterId}
Content-type: application/json
Content-length: 627

{
  "@odata.type": "#microsoft.graph.payloadCompatibleAssignmentFilter",
  "displayName": "Display Name value",
  "description": "Description value",
  "platform": "androidForWork",
  "rule": "Rule value",
  "roleScopeTags": [
    "Role Scope Tags value"
  ],
  "payloads": [
    {
      "@odata.type": "microsoft.graph.payloadByFilter",
      "payloadId": "Payload Id value",
      "payloadType": "deviceConfigurationAndCompliance",
      "groupId": "Group Id value",
      "assignmentFilterType": "include"
    }
  ],
  "assignmentFilterManagementType": "apps",
  "payloadType": "enrollmentRestrictions"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 799

{
  "@odata.type": "#microsoft.graph.payloadCompatibleAssignmentFilter",
  "id": "6d189738-9738-6d18-3897-186d3897186d",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "displayName": "Display Name value",
  "description": "Description value",
  "platform": "androidForWork",
  "rule": "Rule value",
  "roleScopeTags": [
    "Role Scope Tags value"
  ],
  "payloads": [
    {
      "@odata.type": "microsoft.graph.payloadByFilter",
      "payloadId": "Payload Id value",
      "payloadType": "deviceConfigurationAndCompliance",
      "groupId": "Group Id value",
      "assignmentFilterType": "include"
    }
  ],
  "assignmentFilterManagementType": "apps",
  "payloadType": "enrollmentRestrictions"
}
```