---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-14T00:49:00.0000000Z
git_commit_id: 2ee80d5295056dbe835047da030d10511c40b152
---

# configureAssignments action - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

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
POST /deviceAppManagement/mobileApps/{mobileAppId}/configureAssignments
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply JSON representation of the parameters.

The following table shows the parameters that can be used with this action.

| Property | Type | Description |
| --- | --- | --- |
| assignments | [deviceAndAppManagementPayloadAssignment](resources/intune-apps-deviceandappmanagementpayloadassignment) collection |  |

## Response

If successful, this action returns a `204 No Content` response code.

## Example

### Request

Here is an example of the request.

```http
POST https://graph.microsoft.com/beta/deviceAppManagement/mobileApps/{mobileAppId}/configureAssignments

Content-type: application/json
Content-length: 1300

{
  "assignments": [
    {
      "@odata.type": "#microsoft.graph.deviceAndAppManagementPayloadAssignment",
      "id": "24f9df9d-df9d-24f9-9ddf-f9249ddff924",
      "payloadId": "Payload Id value",
      "target": {
        "@odata.type": "microsoft.graph.allLicensedUsersAssignmentTarget",
        "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
        "deviceAndAppManagementAssignmentFilterType": "include"
      },
      "assignmentDetail": {
        "@odata.type": "microsoft.graph.mobileAppAssignmentDetail",
        "intent": "requiredUninstall",
        "settings": {
          "@odata.type": "microsoft.graph.winGetAppAssignmentSettings",
          "notifications": "showReboot",
          "restartSettings": {
            "@odata.type": "microsoft.graph.winGetAppRestartSettings",
            "gracePeriodInMinutes": 4,
            "countdownDisplayBeforeRestartInMinutes": 6,
            "restartNotificationSnoozeDurationInMinutes": 10
          },
          "installTimeSettings": {
            "@odata.type": "microsoft.graph.winGetAppInstallTimeSettings",
            "useLocalTime": true,
            "deadlineDateTime": "2017-01-01T00:00:21.0378955-08:00"
          }
        }
      }
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 204 No Content
```