---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-03-17T00:37:00.0000000Z
git_commit_id: 8b52aa93c9c8d9618282f2219f9d0220adfbc038
---

# Update microsoftStoreForBusinessApp - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [microsoftStoreForBusinessApp](resources/intune-apps-microsoftstoreforbusinessapp) object.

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
PATCH /deviceAppManagement/mobileApps/{mobileAppId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [microsoftStoreForBusinessApp](resources/intune-apps-microsoftstoreforbusinessapp) object.

The following table shows the properties that are required when you create the [microsoftStoreForBusinessApp](resources/intune-apps-microsoftstoreforbusinessapp).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| displayName | String | The admin provided or imported title of the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| description | String | The description of the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| publisher | String | The publisher of the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| largeIcon | [mimeContent](resources/intune-shared-mimecontent) | The large icon, to be displayed in the app details and used for upload of the icon. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| createdDateTime | DateTimeOffset | The date and time the app was created. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| lastModifiedDateTime | DateTimeOffset | The date and time the app was last modified. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| isFeatured | Boolean | The value indicating whether the app is marked as featured by the admin. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| privacyInformationUrl | String | The privacy statement Url. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| informationUrl | String | The more information Url. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| owner | String | The owner of the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| developer | String | The developer of the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| notes | String | Notes for the app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| uploadState | Int32 | The upload state. Possible values are: 0 - `Not Ready`, 1 - `Ready`, 2 - `Processing`. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| publishingState | [mobileAppPublishingState](resources/intune-apps-mobileapppublishingstate) | The publishing state for the app. The app cannot be assigned unless the app is published. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp). Possible values are: `notPublished`, `processing`, `published`. |
| isAssigned | Boolean | The value indicating whether the app is assigned to at least one group. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| roleScopeTagIds | String collection | List of scope tag ids for this mobile app. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| dependentAppCount | Int32 | The total number of dependencies the child app has. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| supersedingAppCount | Int32 | The total number of apps this app directly or indirectly supersedes. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| supersededAppCount | Int32 | The total number of apps this app is directly or indirectly superseded by. This property is read-only. Inherited from [mobileApp](resources/intune-shared-mobileapp) |
| usedLicenseCount | Int32 | The number of Microsoft Store for Business licenses in use. |
| totalLicenseCount | Int32 | The total number of Microsoft Store for Business licenses. |
| productKey | String | The app product key |
| licenseType | [microsoftStoreForBusinessLicenseType](resources/intune-apps-microsoftstoreforbusinesslicensetype) | The app license type. Possible values are: `offline`, `online`. |
| packageIdentityName | String | The app package identifier |
| licensingType | [vppLicensingType](resources/intune-apps-vpplicensingtype) | The supported License Type. |

## Response

If successful, this method returns a `200 OK` response code and an updated [microsoftStoreForBusinessApp](resources/intune-apps-microsoftstoreforbusinessapp) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/mobileApps/{mobileAppId}
Content-type: application/json
Content-length: 1189

{
  "@odata.type": "#microsoft.graph.microsoftStoreForBusinessApp",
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
  "uploadState": 11,
  "publishingState": "processing",
  "isAssigned": true,
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "dependentAppCount": 1,
  "supersedingAppCount": 3,
  "supersededAppCount": 2,
  "usedLicenseCount": 0,
  "totalLicenseCount": 1,
  "productKey": "Product Key value",
  "licenseType": "online",
  "packageIdentityName": "Package Identity Name value",
  "licensingType": {
    "@odata.type": "microsoft.graph.vppLicensingType",
    "supportUserLicensing": true,
    "supportDeviceLicensing": true,
    "supportsUserLicensing": true,
    "supportsDeviceLicensing": true
  }
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1361

{
  "@odata.type": "#microsoft.graph.microsoftStoreForBusinessApp",
  "id": "f33358bc-58bc-f333-bc58-33f3bc5833f3",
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
  "uploadState": 11,
  "publishingState": "processing",
  "isAssigned": true,
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "dependentAppCount": 1,
  "supersedingAppCount": 3,
  "supersededAppCount": 2,
  "usedLicenseCount": 0,
  "totalLicenseCount": 1,
  "productKey": "Product Key value",
  "licenseType": "online",
  "packageIdentityName": "Package Identity Name value",
  "licensingType": {
    "@odata.type": "microsoft.graph.vppLicensingType",
    "supportUserLicensing": true,
    "supportDeviceLicensing": true,
    "supportsUserLicensing": true,
    "supportsDeviceLicensing": true
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/intune-apps-microsoftstoreforbusinessapp-update?view=graph-rest-1.0&accept=text/markdown)
