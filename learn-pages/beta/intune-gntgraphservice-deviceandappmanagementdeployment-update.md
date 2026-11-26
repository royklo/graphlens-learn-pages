---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-10T23:02:00.0000000Z
git_commit_id: a92f9867eb8a68a86436a02a67c80a1748f6772a
---

# Update deviceAndAppManagementDeployment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [deviceAndAppManagementDeployment](resources/intune-gntgraphservice-deviceandappmanagementdeployment) object.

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
PATCH /deviceManagement/deployments/{deviceAndAppManagementDeploymentId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [deviceAndAppManagementDeployment](resources/intune-gntgraphservice-deviceandappmanagementdeployment) object.

The following table shows the properties that are required when you create the [deviceAndAppManagementDeployment](resources/intune-gntgraphservice-deviceandappmanagementdeployment).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key for the resource. |
| deploymentPlanId | String | Key of the device and app management deployment plan. |
| displayName | String | The display name of the deployment plan. |
| description | String | The description of the deployment plan. |
| payloads | [deviceAndAppManagementDeploymentPayload](resources/intune-gntgraphservice-deviceandappmanagementdeploymentpayload) collection | The payloads associated with the device and app management deployment. |
| createdDateTime | DateTimeOffset | The date and time of when the deployment was created (UTC). |
| lastModifiedDateTime | DateTimeOffset | The date and time of when the plan was last modified (UTC). |
| mode | [deviceAndAppManagementDeploymentMode](resources/intune-gntgraphservice-deviceandappmanagementdeploymentmode) | Indicates the device and app management deployment mode. Possible values are: `draft`, `active`, `unknownFutureValue`. |
| state | [deviceAndAppManagementDeploymentState](resources/intune-gntgraphservice-deviceandappmanagementdeploymentstate) | Indicates the device and app management deployment state. Possible values are: `notStarted`, `inProgress`, `canceled`, `paused`, `completed`, `error`, `unknownFutureValue`. |
| ringCount | Int32 | The number of rings in the deployment. |
| startDateTime | DateTimeOffset | The start date and time of the deployment (UTC). |

## Response

If successful, this method returns a `200 OK` response code and an updated [deviceAndAppManagementDeployment](resources/intune-gntgraphservice-deviceandappmanagementdeployment) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/deployments/{deviceAndAppManagementDeploymentId}
Content-type: application/json
Content-length: 587

{
  "@odata.type": "#microsoft.graph.deviceAndAppManagementDeployment",
  "deploymentPlanId": "Deployment Plan Id value",
  "displayName": "Display Name value",
  "description": "Description value",
  "payloads": [
    {
      "@odata.type": "microsoft.graph.deviceAndAppManagementDeploymentPayload",
      "payloadId": "Payload Id value",
      "payloadDisplayName": "Payload Display Name value",
      "payloadType": "Payload Type value"
    }
  ],
  "mode": "active",
  "state": "inProgress",
  "ringCount": 9,
  "startDateTime": "2016-12-31T23:58:46.7156189-08:00"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 759

{
  "@odata.type": "#microsoft.graph.deviceAndAppManagementDeployment",
  "id": "5ce15db1-5db1-5ce1-b15d-e15cb15de15c",
  "deploymentPlanId": "Deployment Plan Id value",
  "displayName": "Display Name value",
  "description": "Description value",
  "payloads": [
    {
      "@odata.type": "microsoft.graph.deviceAndAppManagementDeploymentPayload",
      "payloadId": "Payload Id value",
      "payloadDisplayName": "Payload Display Name value",
      "payloadType": "Payload Type value"
    }
  ],
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "mode": "active",
  "state": "inProgress",
  "ringCount": 9,
  "startDateTime": "2016-12-31T23:58:46.7156189-08:00"
}
```