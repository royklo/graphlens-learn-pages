---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update managedAndroidLobApp - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [managedAndroidLobApp](resources/intune-apps-managedandroidlobapp) object.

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
PATCH /deviceAppManagement/mobileApps/{mobileAppId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [managedAndroidLobApp](resources/intune-apps-managedandroidlobapp) object.

The following table shows the properties that are required when you create the [managedAndroidLobApp](resources/intune-apps-managedandroidlobapp).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. This property is read-only. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| displayName | String | The admin provided or imported title of the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| description | String | The description of the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| publisher | String | The publisher of the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| largeIcon | [mimeContent](resources/intune-shared-mimecontent) | The large icon, to be displayed in the app details and used for upload of the icon. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| createdDateTime | DateTimeOffset | The date and time the app was created. This property is read-only. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| lastModifiedDateTime | DateTimeOffset | The date and time the app was last modified. This property is read-only. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| isFeatured | Boolean | The value indicating whether the app is marked as featured by the admin. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| privacyInformationUrl | String | The privacy statement Url. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| informationUrl | String | The more information Url. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| owner | String | The owner of the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| developer | String | The developer of the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| notes | String | Notes for the app. Inherited from [mobileApp](resources/intune-apps-mobileapp) |
| publishingState | [mobileAppPublishingState](resources/intune-apps-mobileapppublishingstate) | The publishing state for the app. The app cannot be assigned unless the app is published. This property is read-only. Inherited from [mobileApp](resources/intune-apps-mobileapp). The possible values are: `notPublished`, `processing`, `published`. |
| appAvailability | [managedAppAvailability](resources/intune-apps-managedappavailability) | The Application's availability. This property is read-only. Inherited from [managedApp](resources/intune-apps-managedapp). The possible values are: `global`, `lineOfBusiness`. |
| version | String | The Application's version. Inherited from [managedApp](resources/intune-apps-managedapp) |
| committedContentVersion | String | The internal committed content version. Inherited from [managedMobileLobApp](resources/intune-apps-managedmobilelobapp) |
| fileName | String | The name of the main Lob application file. Inherited from [managedMobileLobApp](resources/intune-apps-managedmobilelobapp) |
| size | Int64 | The total size, including all uploaded files. This property is read-only. Inherited from [managedMobileLobApp](resources/intune-apps-managedmobilelobapp) |
| packageId | String | The package identifier. |
| minimumSupportedOperatingSystem | [androidMinimumOperatingSystem](resources/intune-apps-androidminimumoperatingsystem) | The value for the minimum applicable operating system. |
| versionName | String | The version name of managed Android Line of Business (LoB) app. |
| versionCode | String | The version code of managed Android Line of Business (LoB) app. |

## Response

If successful, this method returns a `200 OK` response code and an updated [managedAndroidLobApp](resources/intune-apps-managedandroidlobapp) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceAppManagement/mobileApps/{mobileAppId}
Content-type: application/json
Content-length: 1307

{
  "@odata.type": "#microsoft.graph.managedAndroidLobApp",
  "displayName": "Display Name value",
  "description": "Description value",
  "publisher": "Publisher value",
  "largeIcon": {
    "@odata.type": "microsoft.graph.mimeContent",
    "type": "Type value",
    "value": "dmFsdWU="
  },
  "isFeatured": true,
  "privacyInformationUrl": "https://example.com/privacyInformationUrl/",
  "informationUrl": "https://example.com/informationUrl/",
  "owner": "Owner value",
  "developer": "Developer value",
  "notes": "Notes value",
  "publishingState": "processing",
  "appAvailability": "lineOfBusiness",
  "version": "Version value",
  "committedContentVersion": "Committed Content Version value",
  "fileName": "File Name value",
  "size": 4,
  "packageId": "Package Id value",
  "minimumSupportedOperatingSystem": {
    "@odata.type": "microsoft.graph.androidMinimumOperatingSystem",
    "v4_0": true,
    "v4_0_3": true,
    "v4_1": true,
    "v4_2": true,
    "v4_3": true,
    "v4_4": true,
    "v5_0": true,
    "v5_1": true,
    "v6_0": true,
    "v7_0": true,
    "v7_1": true,
    "v8_0": true,
    "v8_1": true,
    "v9_0": true,
    "v10_0": true,
    "v11_0": true
  },
  "versionName": "Version Name value",
  "versionCode": "Version Code value"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1479

{
  "@odata.type": "#microsoft.graph.managedAndroidLobApp",
  "id": "802b7ed3-7ed3-802b-d37e-2b80d37e2b80",
  "displayName": "Display Name value",
  "description": "Description value",
  "publisher": "Publisher value",
  "largeIcon": {
    "@odata.type": "microsoft.graph.mimeContent",
    "type": "Type value",
    "value": "dmFsdWU="
  },
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "isFeatured": true,
  "privacyInformationUrl": "https://example.com/privacyInformationUrl/",
  "informationUrl": "https://example.com/informationUrl/",
  "owner": "Owner value",
  "developer": "Developer value",
  "notes": "Notes value",
  "publishingState": "processing",
  "appAvailability": "lineOfBusiness",
  "version": "Version value",
  "committedContentVersion": "Committed Content Version value",
  "fileName": "File Name value",
  "size": 4,
  "packageId": "Package Id value",
  "minimumSupportedOperatingSystem": {
    "@odata.type": "microsoft.graph.androidMinimumOperatingSystem",
    "v4_0": true,
    "v4_0_3": true,
    "v4_1": true,
    "v4_2": true,
    "v4_3": true,
    "v4_4": true,
    "v5_0": true,
    "v5_1": true,
    "v6_0": true,
    "v7_0": true,
    "v7_1": true,
    "v8_0": true,
    "v8_1": true,
    "v9_0": true,
    "v10_0": true,
    "v11_0": true
  },
  "versionName": "Version Name value",
  "versionCode": "Version Code value"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-apps-managedandroidlobapp-update?view=graph-rest-beta&accept=text/markdown)
