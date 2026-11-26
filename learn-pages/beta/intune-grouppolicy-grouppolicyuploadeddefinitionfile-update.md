---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update groupPolicyUploadedDefinitionFile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [groupPolicyUploadedDefinitionFile](resources/intune-grouppolicy-grouppolicyuploadeddefinitionfile) object.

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
PATCH /deviceManagement/groupPolicyUploadedDefinitionFiles/{groupPolicyUploadedDefinitionFileId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [groupPolicyUploadedDefinitionFile](resources/intune-grouppolicy-grouppolicyuploadeddefinitionfile) object.

The following table shows the properties that are required when you create the [groupPolicyUploadedDefinitionFile](resources/intune-grouppolicy-grouppolicyuploadeddefinitionfile).

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The localized friendly name of the ADMX file. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| description | String | The localized description of the policy settings in the ADMX file. The default value is empty. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| languageCodes | String collection | The supported language codes for the ADMX file. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| targetPrefix | String | Specifies the logical name that refers to the namespace within the ADMX file. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| targetNamespace | String | Specifies the URI used to identify the namespace within the ADMX file. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| policyType | [groupPolicyType](resources/intune-grouppolicy-grouppolicytype) | Specifies the type of group policy. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile). Possible values are: `admxBacked`, `admxIngested`. |
| revision | String | The revision version associated with the file. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| fileName | String | The file name of the ADMX file without the path. For example: edge.admx Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| id | String | Key of the entity. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| lastModifiedDateTime | DateTimeOffset | The date and time the entity was last modified. Inherited from [groupPolicyDefinitionFile](resources/intune-grouppolicy-grouppolicydefinitionfile) |
| status | [groupPolicyUploadedDefinitionFileStatus](resources/intune-grouppolicy-grouppolicyuploadeddefinitionfilestatus) | The upload status of the uploaded ADMX file. Possible values are: `none`, `uploadInProgress`, `available`, `assigned`, `removalInProgress`, `uploadFailed`, `removalFailed`. |
| content | Binary | The contents of the uploaded ADMX file. |
| uploadDateTime | DateTimeOffset | The uploaded time of the uploaded ADMX file. |
| defaultLanguageCode | String | The default language of the uploaded ADMX file. |
| groupPolicyUploadedLanguageFiles | [groupPolicyUploadedLanguageFile](resources/intune-grouppolicy-grouppolicyuploadedlanguagefile) collection | The list of ADML files associated with the uploaded ADMX file. |

## Response

If successful, this method returns a `200 OK` response code and an updated [groupPolicyUploadedDefinitionFile](resources/intune-grouppolicy-grouppolicyuploadeddefinitionfile) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/groupPolicyUploadedDefinitionFiles/{groupPolicyUploadedDefinitionFileId}
Content-type: application/json
Content-length: 922

{
  "@odata.type": "#microsoft.graph.groupPolicyUploadedDefinitionFile",
  "displayName": "Display Name value",
  "description": "Description value",
  "languageCodes": [
    "Language Codes value"
  ],
  "targetPrefix": "Target Prefix value",
  "targetNamespace": "Target Namespace value",
  "policyType": "admxIngested",
  "revision": "Revision value",
  "fileName": "File Name value",
  "status": "uploadInProgress",
  "content": "Y29udGVudA==",
  "uploadDateTime": "2016-12-31T23:58:46.5747426-08:00",
  "defaultLanguageCode": "Default Language Code value",
  "groupPolicyUploadedLanguageFiles": [
    {
      "@odata.type": "microsoft.graph.groupPolicyUploadedLanguageFile",
      "fileName": "File Name value",
      "languageCode": "Language Code value",
      "content": "Y29udGVudA==",
      "id": "Id value",
      "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00"
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1035

{
  "@odata.type": "#microsoft.graph.groupPolicyUploadedDefinitionFile",
  "displayName": "Display Name value",
  "description": "Description value",
  "languageCodes": [
    "Language Codes value"
  ],
  "targetPrefix": "Target Prefix value",
  "targetNamespace": "Target Namespace value",
  "policyType": "admxIngested",
  "revision": "Revision value",
  "fileName": "File Name value",
  "id": "0ce1a8cf-a8cf-0ce1-cfa8-e10ccfa8e10c",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "status": "uploadInProgress",
  "content": "Y29udGVudA==",
  "uploadDateTime": "2016-12-31T23:58:46.5747426-08:00",
  "defaultLanguageCode": "Default Language Code value",
  "groupPolicyUploadedLanguageFiles": [
    {
      "@odata.type": "microsoft.graph.groupPolicyUploadedLanguageFile",
      "fileName": "File Name value",
      "languageCode": "Language Code value",
      "content": "Y29udGVudA==",
      "id": "Id value",
      "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00"
    }
  ]
}
```