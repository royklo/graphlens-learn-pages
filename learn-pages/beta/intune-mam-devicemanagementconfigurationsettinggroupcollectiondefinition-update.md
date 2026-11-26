---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-08T23:59:00.0000000Z
git_commit_id: c03b91d7953293f0cad86ef442f29398f359b69c
---

# Update deviceManagementConfigurationSettingGroupCollectionDefinition - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [deviceManagementConfigurationSettingGroupCollectionDefinition](resources/intune-mam-devicemanagementconfigurationsettinggroupcollectiondefinition) object.

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.ReadWrite.All, DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/targetedManagedAppConfigurations/{targetedManagedAppConfigurationId}/settings/{deviceManagementConfigurationSettingId}/settingDefinitions/{deviceManagementConfigurationSettingDefinitionId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [deviceManagementConfigurationSettingGroupCollectionDefinition](resources/intune-mam-devicemanagementconfigurationsettinggroupcollectiondefinition) object.

The following table shows the properties that are required when you create the [deviceManagementConfigurationSettingGroupCollectionDefinition](resources/intune-mam-devicemanagementconfigurationsettinggroupcollectiondefinition).

| Property | Type | Description |
| --- | --- | --- |
| applicability | [deviceManagementConfigurationSettingApplicability](resources/intune-shared-devicemanagementconfigurationsettingapplicability) | Details which device setting is applicable on Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| accessTypes | [deviceManagementConfigurationSettingAccessTypes](resources/intune-shared-devicemanagementconfigurationsettingaccesstypes) | Read/write access mode of the setting Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition). The possible values are: `none`, `add`, `copy`, `delete`, `get`, `replace`, `execute`. |
| keywords | String collection | Tokens which to search settings on Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| infoUrls | String collection | List of links more info for the setting can be found at Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| occurrence | [deviceManagementConfigurationSettingOccurrence](resources/intune-shared-devicemanagementconfigurationsettingoccurrence) | Indicates whether the setting is required or not Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| baseUri | String | Base CSP Path Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| offsetUri | String | Offset CSP Path from Base Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| rootDefinitionId | String | Root setting definition if the setting is a child setting. Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| categoryId | String | Specifies the area group under which the setting is configured in a specified configuration service provider (CSP) Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| settingUsage | [deviceManagementConfigurationSettingUsage](resources/intune-shared-devicemanagementconfigurationsettingusage) | Setting type, for example, configuration and compliance Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition). The possible values are: `none`, `configuration`, `compliance`. |
| uxBehavior | [deviceManagementConfigurationControlType](resources/intune-shared-devicemanagementconfigurationcontroltype) | Setting control type representation in the UX Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition). The possible values are: `default`, `dropdown`, `smallTextBox`, `largeTextBox`, `toggle`, `multiheaderGrid`, `contextPane`. |
| visibility | [deviceManagementConfigurationSettingVisibility](resources/intune-shared-devicemanagementconfigurationsettingvisibility) | Setting visibility scope to UX Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition). The possible values are: `none`, `settingsCatalog`, `template`. |
| referredSettingInformationList | [deviceManagementConfigurationReferredSettingInformation](resources/intune-shared-devicemanagementconfigurationreferredsettinginformation) collection | List of referred setting information. Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| id | String | Identifier for item Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| description | String | Description of the item Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| helpText | String | Help text of the item Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| name | String | Name of the item Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| displayName | String | Display name of the item Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| version | String | Item Version Inherited from [deviceManagementConfigurationSettingDefinition](resources/intune-shared-devicemanagementconfigurationsettingdefinition) |
| childIds | String collection | Dependent child settings to this group of settings Inherited from [deviceManagementConfigurationSettingGroupDefinition](resources/intune-shared-devicemanagementconfigurationsettinggroupdefinition) |
| dependentOn | [deviceManagementConfigurationDependentOn](resources/intune-shared-devicemanagementconfigurationdependenton) collection | List of Dependencies for the setting group Inherited from [deviceManagementConfigurationSettingGroupDefinition](resources/intune-shared-devicemanagementconfigurationsettinggroupdefinition) |
| dependedOnBy | [deviceManagementConfigurationSettingDependedOnBy](resources/intune-shared-devicemanagementconfigurationsettingdependedonby) collection | List of child settings that depend on this setting Inherited from [deviceManagementConfigurationSettingGroupDefinition](resources/intune-shared-devicemanagementconfigurationsettinggroupdefinition) |
| maximumCount | Int32 | Maximum number of setting group count in the collection |
| minimumCount | Int32 | Minimum number of setting group count in the collection |

## Response

If successful, this method returns a `200 OK` response code and an updated [deviceManagementConfigurationSettingGroupCollectionDefinition](resources/intune-mam-devicemanagementconfigurationsettinggroupcollectiondefinition) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/targetedManagedAppConfigurations/{targetedManagedAppConfigurationId}/settings/{deviceManagementConfigurationSettingId}/settingDefinitions/{deviceManagementConfigurationSettingDefinitionId}
Content-type: application/json
Content-length: 1787

{
  "@odata.type": "#microsoft.graph.deviceManagementConfigurationSettingGroupCollectionDefinition",
  "applicability": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingApplicability",
    "description": "Description value",
    "platform": "android",
    "deviceMode": "kiosk",
    "technologies": "mdm"
  },
  "accessTypes": "add",
  "keywords": [
    "Keywords value"
  ],
  "infoUrls": [
    "Info Urls value"
  ],
  "occurrence": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingOccurrence",
    "minDeviceOccurrence": 3,
    "maxDeviceOccurrence": 3
  },
  "baseUri": "Base Uri value",
  "offsetUri": "Offset Uri value",
  "rootDefinitionId": "Root Definition Id value",
  "categoryId": "Category Id value",
  "settingUsage": "configuration",
  "uxBehavior": "dropdown",
  "visibility": "settingsCatalog",
  "referredSettingInformationList": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationReferredSettingInformation",
      "settingDefinitionId": "Setting Definition Id value"
    }
  ],
  "description": "Description value",
  "helpText": "Help Text value",
  "name": "Name value",
  "displayName": "Display Name value",
  "version": "Version value",
  "childIds": [
    "Child Ids value"
  ],
  "dependentOn": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationDependentOn",
      "dependentOn": "Dependent On value",
      "parentSettingId": "Parent Setting Id value"
    }
  ],
  "dependedOnBy": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingDependedOnBy",
      "dependedOnBy": "Depended On By value",
      "required": true
    }
  ],
  "maximumCount": 12,
  "minimumCount": 12
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1836

{
  "@odata.type": "#microsoft.graph.deviceManagementConfigurationSettingGroupCollectionDefinition",
  "applicability": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingApplicability",
    "description": "Description value",
    "platform": "android",
    "deviceMode": "kiosk",
    "technologies": "mdm"
  },
  "accessTypes": "add",
  "keywords": [
    "Keywords value"
  ],
  "infoUrls": [
    "Info Urls value"
  ],
  "occurrence": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingOccurrence",
    "minDeviceOccurrence": 3,
    "maxDeviceOccurrence": 3
  },
  "baseUri": "Base Uri value",
  "offsetUri": "Offset Uri value",
  "rootDefinitionId": "Root Definition Id value",
  "categoryId": "Category Id value",
  "settingUsage": "configuration",
  "uxBehavior": "dropdown",
  "visibility": "settingsCatalog",
  "referredSettingInformationList": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationReferredSettingInformation",
      "settingDefinitionId": "Setting Definition Id value"
    }
  ],
  "id": "739da194-a194-739d-94a1-9d7394a19d73",
  "description": "Description value",
  "helpText": "Help Text value",
  "name": "Name value",
  "displayName": "Display Name value",
  "version": "Version value",
  "childIds": [
    "Child Ids value"
  ],
  "dependentOn": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationDependentOn",
      "dependentOn": "Dependent On value",
      "parentSettingId": "Parent Setting Id value"
    }
  ],
  "dependedOnBy": [
    {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingDependedOnBy",
      "dependedOnBy": "Depended On By value",
      "required": true
    }
  ],
  "maximumCount": 12,
  "minimumCount": 12
}
```