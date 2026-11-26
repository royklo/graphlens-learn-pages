---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update windowsMicrosoftEdgeApp - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [windowsMicrosoftEdgeApp](resources/intune-apps-windowsmicrosoftedgeapp) object.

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

In the request body, supply a JSON representation for the [windowsMicrosoftEdgeApp](resources/intune-apps-windowsmicrosoftedgeapp) object.

The following table shows the properties that are required when you create the [windowsMicrosoftEdgeApp](resources/intune-apps-windowsmicrosoftedgeapp).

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
| channel | [microsoftEdgeChannel](resources/intune-apps-microsoftedgechannel) | The channel to install on target devices. The possible values are dev, beta, and stable. By default, this property is set to dev. The possible values are: `dev`, `beta`, `stable`, `unknownFutureValue`. |
| displayLanguageLocale | String | The language locale to use when the Edge app displays text to the user. |

## Response

If successful, this method returns a `200 OK` response code and an updated [windowsMicrosoftEdgeApp](resources/intune-apps-windowsmicrosoftedgeapp) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/v1.0/deviceAppManagement/mobileApps/{mobileAppId}
Content-type: application/json
Content-length: 671

{
  "@odata.type": "#microsoft.graph.windowsMicrosoftEdgeApp",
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
  "channel": "beta",
  "displayLanguageLocale": "Display Language Locale value"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 843

{
  "@odata.type": "#microsoft.graph.windowsMicrosoftEdgeApp",
  "id": "a4d4a316-a316-a4d4-16a3-d4a416a3d4a4",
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
  "channel": "beta",
  "displayLanguageLocale": "Display Language Locale value"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/intune-apps-windowsmicrosoftedgeapp-update?view=graph-rest-beta&accept=text/markdown)
