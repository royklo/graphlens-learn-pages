---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-12-16T03:36:00.0000000Z
git_commit_id: ae1ec523621d9176ec50ac2eb4fbe30d3b836271
---

# Update iosLobAppProvisioningConfigurationAssignment - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [iosLobAppProvisioningConfigurationAssignment](resources/intune-apps-ioslobappprovisioningconfigurationassignment) object.

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/iosLobAppProvisioningConfigurations/{iosLobAppProvisioningConfigurationId}/assignments/{iosLobAppProvisioningConfigurationAssignmentId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [iosLobAppProvisioningConfigurationAssignment](resources/intune-apps-ioslobappprovisioningconfigurationassignment) object.

The following table shows the properties that are required when you create the [iosLobAppProvisioningConfigurationAssignment](resources/intune-apps-ioslobappprovisioningconfigurationassignment).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. |
| target | [deviceAndAppManagementAssignmentTarget](resources/intune-shared-deviceandappmanagementassignmenttarget) | The target group assignment defined by the admin. |

## Response

If successful, this method returns a `200 OK` response code and an updated [iosLobAppProvisioningConfigurationAssignment](resources/intune-apps-ioslobappprovisioningconfigurationassignment) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceAppManagement/iosLobAppProvisioningConfigurations/{iosLobAppProvisioningConfigurationId}/assignments/{iosLobAppProvisioningConfigurationAssignmentId}
Content-type: application/json
Content-length: 351

{
  "@odata.type": "#microsoft.graph.iosLobAppProvisioningConfigurationAssignment",
  "target": {
    "@odata.type": "microsoft.graph.deviceAndAppManagementAssignmentTarget",
    "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
    "deviceAndAppManagementAssignmentFilterType": "include"
  }
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 400

{
  "@odata.type": "#microsoft.graph.iosLobAppProvisioningConfigurationAssignment",
  "id": "eac7008e-008e-eac7-8e00-c7ea8e00c7ea",
  "target": {
    "@odata.type": "microsoft.graph.deviceAndAppManagementAssignmentTarget",
    "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
    "deviceAndAppManagementAssignmentFilterType": "include"
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-apps-ioslobappprovisioningconfigurationassignment-update?view=graph-rest-beta&accept=text/markdown)
