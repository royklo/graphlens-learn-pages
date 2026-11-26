---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update softwareUpdateStatusSummary - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [softwareUpdateStatusSummary](resources/intune-deviceconfig-softwareupdatestatussummary) object.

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
PATCH /deviceManagement/softwareUpdateStatusSummary
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [softwareUpdateStatusSummary](resources/intune-deviceconfig-softwareupdatestatussummary) object.

The following table shows the properties that are required when you create the [softwareUpdateStatusSummary](resources/intune-deviceconfig-softwareupdatestatussummary).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. |
| displayName | String | The name of the policy. |
| compliantDeviceCount | Int32 | Number of compliant devices. |
| nonCompliantDeviceCount | Int32 | Number of non compliant devices. |
| remediatedDeviceCount | Int32 | Number of remediated devices. |
| errorDeviceCount | Int32 | Number of devices had error. |
| unknownDeviceCount | Int32 | Number of unknown devices. |
| conflictDeviceCount | Int32 | Number of conflict devices. |
| notApplicableDeviceCount | Int32 | Number of not applicable devices. |
| compliantUserCount | Int32 | Number of compliant users. |
| nonCompliantUserCount | Int32 | Number of non compliant users. |
| remediatedUserCount | Int32 | Number of remediated users. |
| errorUserCount | Int32 | Number of users had error. |
| unknownUserCount | Int32 | Number of unknown users. |
| conflictUserCount | Int32 | Number of conflict users. |
| notApplicableUserCount | Int32 | Number of not applicable users. |

## Response

If successful, this method returns a `200 OK` response code and an updated [softwareUpdateStatusSummary](resources/intune-deviceconfig-softwareupdatestatussummary) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/softwareUpdateStatusSummary
Content-type: application/json
Content-length: 518

{
  "@odata.type": "#microsoft.graph.softwareUpdateStatusSummary",
  "displayName": "Display Name value",
  "compliantDeviceCount": 4,
  "nonCompliantDeviceCount": 7,
  "remediatedDeviceCount": 5,
  "errorDeviceCount": 0,
  "unknownDeviceCount": 2,
  "conflictDeviceCount": 3,
  "notApplicableDeviceCount": 8,
  "compliantUserCount": 2,
  "nonCompliantUserCount": 5,
  "remediatedUserCount": 3,
  "errorUserCount": 14,
  "unknownUserCount": 0,
  "conflictUserCount": 1,
  "notApplicableUserCount": 6
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 567

{
  "@odata.type": "#microsoft.graph.softwareUpdateStatusSummary",
  "id": "4f71421f-421f-4f71-1f42-714f1f42714f",
  "displayName": "Display Name value",
  "compliantDeviceCount": 4,
  "nonCompliantDeviceCount": 7,
  "remediatedDeviceCount": 5,
  "errorDeviceCount": 0,
  "unknownDeviceCount": 2,
  "conflictDeviceCount": 3,
  "notApplicableDeviceCount": 8,
  "compliantUserCount": 2,
  "nonCompliantUserCount": 5,
  "remediatedUserCount": 3,
  "errorUserCount": 14,
  "unknownUserCount": 0,
  "conflictUserCount": 1,
  "notApplicableUserCount": 6
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/intune-deviceconfig-softwareupdatestatussummary-update?view=graph-rest-1.0&accept=text/markdown)
