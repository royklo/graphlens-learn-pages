---
ms.date: 2024-12-04T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 52fb07ddd31235d674ba39d3edd2a2dd0f4dde8c
---

# Create cloudPcUserSetting - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [cloudPcUserSetting](resources/cloudpcusersetting) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/userSettings
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [cloudPcUserSetting](resources/cloudpcusersetting) object.

The following table lists the properties that are required when you create the [cloudPcUserSetting](resources/cloudpcusersetting).

| Property | Type | Description |
| --- | --- | --- |
| crossRegionDisasterRecoverySetting | [cloudPcCrossRegionDisasterRecoverySetting](resources/cloudpccrossregiondisasterrecoverysetting) | Indicates cross-region disaster recovery settings for the user's Cloud PC. |
| displayName | String | The setting name as it appears in the UI. |
| lastModifiedDateTime | DateTimeOffset | The last date and time the setting was modified. The timestamp type represents the date and time information using ISO 8601 format and is always in UTC. For example, midnight UTC on Jan 1, 2014 is `2014-01-01T00:00:00Z`. |
| localAdminEnabled | Boolean | To turn on the local admin option, change this setting to `true`. |
| provisioningSourceType | [cloudPcProvisioningSourceType](resources/cloudpcusersetting#cloudpcprovisioningsourcetype-values) | Indicates the provisioning source of the Cloud PC prepared for an end user. The possible values are: `image`, `snapshot`, `unknownFutureValue`. The default value is `image`. If this property isn't set or set to `null`, its functionality is the same as setting it to `image`. |
| restorePointSetting | [cloudPcRestorePointSetting](resources/cloudpcrestorepointsetting) | Defines how frequently a restore point is created (that is, a snapshot is taken) for users' provisioned Cloud PCs (default is 12 hours), and whether the user is allowed to restore their own Cloud PCs to a backup made at a specific point in time. |
| selfServiceEnabled (deprecated) | Boolean | To turn on the self service option, change this setting to `true`. The **selfServiceEnabled** property is deprecated and stopped returning data on December 1, 2023. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudPcUserSetting](resources/cloudpcusersetting) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/userSettings
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.cloudPcUserSetting",
  "displayName": "Example",
  "selfServiceEnabled": false,
  "localAdminEnabled": true,
  "crossRegionDisasterRecoverySetting": {
     "crossRegionDisasterRecoveryEnabled": false,
     "maintainCrossRegionRestorePointEnabled": true,
     "disasterRecoveryNetworkSetting": {
        "regionName": "westus",
        "regionGroup": "usEast"
      },
      "disasterRecoveryType": "premium",
      "userInitiatedDisasterRecoveryAllowed": true
  },
  "provisioningSourceType": "image",
  "restorePointSetting": {
    "frequencyInHours": 16,
    "frequencyType": "sixteenHours",
    "userRestoreEnabled": true
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.cloudPcUserSetting",
  "id": "556092f8-92f8-5560-f892-6055f8926055",
  "displayName": "Example",
  "selfServiceEnabled": false,
  "localAdminEnabled": true,
  "crossRegionDisasterRecoverySetting": {
     "crossRegionDisasterRecoveryEnabled": false,
     "maintainCrossRegionRestorePointEnabled": true,
     "disasterRecoveryNetworkSetting": {
        "regionName": "westus",
        "regionGroup": "usEast"
      },
      "disasterRecoveryType": "premium",
      "userInitiatedDisasterRecoveryAllowed": true
  },
  "restorePointSetting": {
    "frequencyInHours": 16,
    "frequencyType": "sixteenHours",
    "userRestoreEnabled": true
  },
  "provisioningSourceType": "image",
  "lastModifiedDateTime": "2021-02-01T10:29:57Z"  
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-post-usersettings?view=graph-rest-1.0&accept=text/markdown)
