---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update macOSCustomConfiguration - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [macOSCustomConfiguration](resources/intune-deviceconfig-macoscustomconfiguration) object.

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
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [macOSCustomConfiguration](resources/intune-deviceconfig-macoscustomconfiguration) object.

The following table shows the properties that are required when you create the [macOSCustomConfiguration](resources/intune-deviceconfig-macoscustomconfiguration).

| Property | Type | Description | - |
| --- | --- | --- | --- |
| id | String | Key of the entity. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| lastModifiedDateTime | DateTimeOffset | DateTime the object was last modified. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| createdDateTime | DateTimeOffset | DateTime the object was created. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| description | String | Admin provided description of the Device Configuration. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| displayName | String | Admin provided name of the device configuration. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| version | Int32 | Version of the device configuration. Inherited from [deviceConfiguration](resources/intune-deviceconfig-deviceconfiguration) |  |
| payloadName | String | Name that is displayed to the user. |  |
| payloadFileName | String | Payload file name (\*.mobileconfig | \*.xml). |
| payload | Binary | Payload. (UTF8 encoded byte array) |  |

## Response

If successful, this method returns a `200 OK` response code and an updated [macOSCustomConfiguration](resources/intune-deviceconfig-macoscustomconfiguration) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceManagement/deviceConfigurations/{deviceConfigurationId}
Content-type: application/json
Content-length: 281

{
  "@odata.type": "#microsoft.graph.macOSCustomConfiguration",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "payloadName": "Payload Name value",
  "payloadFileName": "Payload File Name value",
  "payload": "cGF5bG9hZA=="
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 453

{
  "@odata.type": "#microsoft.graph.macOSCustomConfiguration",
  "id": "a253835d-835d-a253-5d83-53a25d8353a2",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "payloadName": "Payload Name value",
  "payloadFileName": "Payload File Name value",
  "payload": "cGF5bG9hZA=="
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-deviceconfig-macoscustomconfiguration-update?view=graph-rest-beta&accept=text/markdown)
