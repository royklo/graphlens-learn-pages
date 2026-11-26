---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-08T23:59:00.0000000Z
git_commit_id: c03b91d7953293f0cad86ef442f29398f359b69c
---

# Update win32LobAppUninstallPowerShellScript - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [win32LobAppUninstallPowerShellScript](resources/intune-apps-win32lobappuninstallpowershellscript) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/mobileApps/{mobileAppId}/contentVersions/{mobileAppContentId}/scripts/{mobileAppContentScriptId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [win32LobAppUninstallPowerShellScript](resources/intune-apps-win32lobappuninstallpowershellscript) object.

The following table shows the properties that are required when you create the [win32LobAppUninstallPowerShellScript](resources/intune-apps-win32lobappuninstallpowershellscript).

| Property | Type | Description |
| --- | --- | --- |
| id | String | The unique identifier of the script associated with a mobileLobApp entity. This property is read-only. Inherited from [mobileAppContentScript](resources/intune-apps-mobileappcontentscript) |
| displayName | String | The display name for the script. Inherited from [mobileAppContentScript](resources/intune-apps-mobileappcontentscript) |
| content | String | The content of the script. This is a Base64-encoded representation of the script's original content. The content has a maximum size limit of 100KB. Inherited from [mobileAppContentScript](resources/intune-apps-mobileappcontentscript) |
| state | [mobileAppContentScriptState](resources/intune-apps-mobileappcontentscriptstate) | Indicates the state of the script upload. Possible values are commitPending, commitSuccess, and commitFailed. This property is read-only. Inherited from [mobileAppContentScript](resources/intune-apps-mobileappcontentscript). Possible values are: `commitPending`, `commitSuccess`, `commitFailed`, `unknownFutureValue`. |
| enforceSignatureCheck | Boolean | Indicates whether or not to enforce a signature check when running the script. When TRUE, the script cannot be run without enforcing a signature check. When FALSE, no signature check will be enforced when running the script. Default value is FALSE. Inherited from [win32LobAppScript](resources/intune-apps-win32lobappscript) |
| runAs32Bit | Boolean | Indicates whether the script will run as 32-bit or 64-bit. When TRUE, the script will run as 32-bit. When FALSE, the script will run as 64-bit. Default value is FALSE. Inherited from [win32LobAppScript](resources/intune-apps-win32lobappscript) |

## Response

If successful, this method returns a `200 OK` response code and an updated [win32LobAppUninstallPowerShellScript](resources/intune-apps-win32lobappuninstallpowershellscript) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/mobileApps/{mobileAppId}/contentVersions/{mobileAppContentId}/scripts/{mobileAppContentScriptId}
Content-type: application/json
Content-length: 235

{
  "@odata.type": "#microsoft.graph.win32LobAppUninstallPowerShellScript",
  "displayName": "Display Name value",
  "content": "Content value",
  "state": "commitSuccess",
  "enforceSignatureCheck": true,
  "runAs32Bit": true
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 284

{
  "@odata.type": "#microsoft.graph.win32LobAppUninstallPowerShellScript",
  "id": "292707a4-07a4-2927-a407-2729a4072729",
  "displayName": "Display Name value",
  "content": "Content value",
  "state": "commitSuccess",
  "enforceSignatureCheck": true,
  "runAs32Bit": true
}
```