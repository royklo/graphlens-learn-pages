---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-10T23:02:00.0000000Z
git_commit_id: a92f9867eb8a68a86436a02a67c80a1748f6772a
---

# Get deviceAndAppManagementAssignment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Read properties and relationships of the [deviceAndAppManagementAssignment](resources/intune-gntgraphservice-deviceandappmanagementassignment) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All |

## HTTP Request

```http
GET /deviceManagement/targetPayloadAssignments/{deviceAndAppManagementAssignmentId}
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

If successful, this method returns a `200 OK` response code and [deviceAndAppManagementAssignment](resources/intune-gntgraphservice-deviceandappmanagementassignment) object in the response body.

## Example

### Request

Here is an example of the request.

```http
GET https://graph.microsoft.com/beta/deviceManagement/targetPayloadAssignments/{deviceAndAppManagementAssignmentId}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1077

{
  "value": {
    "@odata.type": "#microsoft.graph.deviceAndAppManagementAssignment",
    "id": "34a07b9f-7b9f-34a0-9f7b-a0349f7ba034",
    "payloadId": "Payload Id value",
    "payloadDisplayName": "Payload Display Name value",
    "payloadDescription": "Payload Description value",
    "assignmentFilterDisplayName": "Assignment Filter Display Name value",
    "payloadTypeName": "settingsCatalog",
    "target": {
      "@odata.type": "microsoft.graph.organizationalUnitAssignmentTarget",
      "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
      "deviceAndAppManagementAssignmentFilterType": "include",
      "organizationalUnitId": "Organizational Unit Id value",
      "assignmentConflictSetting": {
        "@odata.type": "microsoft.graph.organizationalUnitAssignmentConflictSetting",
        "assignmentOverride": "denied",
        "versionNumber": 13
      }
    },
    "assignmentLinkType": "direct",
    "managementArea": "deviceConfiguration",
    "platformType": "androidForWork"
  }
}
```