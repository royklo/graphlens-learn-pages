---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update deviceManagementAbstractComplexSettingDefinition - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [deviceManagementAbstractComplexSettingDefinition](resources/intune-deviceintent-devicemanagementabstractcomplexsettingdefinition) object.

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
PATCH /deviceManagement/settingDefinitions/{deviceManagementSettingDefinitionId}
PATCH /deviceManagement/categories/{deviceManagementSettingCategoryId}/settingDefinitions/{deviceManagementSettingDefinitionId}
PATCH /deviceManagement/intents/{deviceManagementIntentId}/categories/{deviceManagementIntentSettingCategoryId}/settingDefinitions/{deviceManagementSettingDefinitionId}
PATCH /deviceManagement/templates/{deviceManagementTemplateId}/categories/{deviceManagementTemplateSettingCategoryId}/settingDefinitions/{deviceManagementSettingDefinitionId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [deviceManagementAbstractComplexSettingDefinition](resources/intune-deviceintent-devicemanagementabstractcomplexsettingdefinition) object.

The following table shows the properties that are required when you create the [deviceManagementAbstractComplexSettingDefinition](resources/intune-deviceintent-devicemanagementabstractcomplexsettingdefinition).

| Property | Type | Description |
| --- | --- | --- |
| id | String | The ID of the setting definition Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| valueType | [deviceManangementIntentValueType](resources/intune-deviceintent-devicemanangementintentvaluetype) | The data type of the value Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition). Possible values are: `integer`, `boolean`, `string`, `complex`, `collection`, `abstractComplex`. |
| displayName | String | The setting's display name Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| isTopLevel | Boolean | If the setting is top level, it can be configured without the need to be wrapped in a collection or complex setting Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| description | String | The setting's description Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| placeholderText | String | Placeholder text as an example of valid input Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| documentationUrl | String | Url to setting documentation Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| headerTitle | String | title of the setting header represents a category/section of a setting/settings Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| headerSubtitle | String | subtitle of the setting header for more details about the category/section Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| keywords | String collection | Keywords associated with the setting Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| constraints | [deviceManagementConstraint](resources/intune-deviceintent-devicemanagementconstraint) collection | Collection of constraints for the setting value Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| dependencies | [deviceManagementSettingDependency](resources/intune-deviceintent-devicemanagementsettingdependency) collection | Collection of dependencies on other settings Inherited from [deviceManagementSettingDefinition](resources/intune-deviceintent-devicemanagementsettingdefinition) |
| implementations | String collection | List of definition IDs for all possible implementations of this abstract complex setting |

## Response

If successful, this method returns a `200 OK` response code and an updated [deviceManagementAbstractComplexSettingDefinition](resources/intune-deviceintent-devicemanagementabstractcomplexsettingdefinition) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/settingDefinitions/{deviceManagementSettingDefinitionId}
Content-type: application/json
Content-length: 1088

{
  "@odata.type": "#microsoft.graph.deviceManagementAbstractComplexSettingDefinition",
  "valueType": "boolean",
  "displayName": "Display Name value",
  "isTopLevel": true,
  "description": "Description value",
  "placeholderText": "Placeholder Text value",
  "documentationUrl": "https://example.com/documentationUrl/",
  "headerTitle": "Header Title value",
  "headerSubtitle": "Header Subtitle value",
  "keywords": [
    "Keywords value"
  ],
  "constraints": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingAppConstraint",
      "supportedTypes": [
        "Supported Types value"
      ]
    }
  ],
  "dependencies": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingDependency",
      "definitionId": "Definition Id value",
      "constraints": [
        {
          "@odata.type": "microsoft.graph.deviceManagementSettingAppConstraint",
          "supportedTypes": [
            "Supported Types value"
          ]
        }
      ]
    }
  ],
  "implementations": [
    "Implementations value"
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1137

{
  "@odata.type": "#microsoft.graph.deviceManagementAbstractComplexSettingDefinition",
  "id": "1b703309-3309-1b70-0933-701b0933701b",
  "valueType": "boolean",
  "displayName": "Display Name value",
  "isTopLevel": true,
  "description": "Description value",
  "placeholderText": "Placeholder Text value",
  "documentationUrl": "https://example.com/documentationUrl/",
  "headerTitle": "Header Title value",
  "headerSubtitle": "Header Subtitle value",
  "keywords": [
    "Keywords value"
  ],
  "constraints": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingAppConstraint",
      "supportedTypes": [
        "Supported Types value"
      ]
    }
  ],
  "dependencies": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingDependency",
      "definitionId": "Definition Id value",
      "constraints": [
        {
          "@odata.type": "microsoft.graph.deviceManagementSettingAppConstraint",
          "supportedTypes": [
            "Supported Types value"
          ]
        }
      ]
    }
  ],
  "implementations": [
    "Implementations value"
  ]
}
```