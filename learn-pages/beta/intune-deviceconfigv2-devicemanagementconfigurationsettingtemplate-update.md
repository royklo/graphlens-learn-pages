---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update deviceManagementConfigurationSettingTemplate - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [deviceManagementConfigurationSettingTemplate](resources/intune-deviceconfigv2-devicemanagementconfigurationsettingtemplate) object.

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
PATCH /deviceManagement/templateSettings/{deviceManagementConfigurationSettingTemplateId}
PATCH /deviceManagement/configurationPolicyTemplates/{deviceManagementConfigurationPolicyTemplateId}/settingTemplates/{deviceManagementConfigurationSettingTemplateId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [deviceManagementConfigurationSettingTemplate](resources/intune-deviceconfigv2-devicemanagementconfigurationsettingtemplate) object.

The following table shows the properties that are required when you create the [deviceManagementConfigurationSettingTemplate](resources/intune-deviceconfigv2-devicemanagementconfigurationsettingtemplate).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of this setting template within the policy template which contains it. Automatically generated. |
| settingInstanceTemplate | [deviceManagementConfigurationSettingInstanceTemplate](resources/intune-deviceconfigv2-devicemanagementconfigurationsettinginstancetemplate) | Setting Instance Template |

## Response

If successful, this method returns a `200 OK` response code and an updated [deviceManagementConfigurationSettingTemplate](resources/intune-deviceconfigv2-devicemanagementconfigurationsettingtemplate) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/templateSettings/{deviceManagementConfigurationSettingTemplateId}
Content-type: application/json
Content-length: 1310

{
  "@odata.type": "#microsoft.graph.deviceManagementConfigurationSettingTemplate",
  "settingInstanceTemplate": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSimpleSettingInstanceTemplate",
    "settingInstanceTemplateId": "Setting Instance Template Id value",
    "settingDefinitionId": "Setting Definition Id value",
    "isRequired": true,
    "auditRuleInformation": {
      "@odata.type": "microsoft.graph.deviceManagementAuditPowerShellRuleDetail",
      "auditType": "registry",
      "auditRuleMetadata": {
        "@odata.type": "microsoft.graph.deviceManagementAuditRuleMetadata",
        "metadataType": "stig",
        "ruleId": "Rule Id value",
        "ruleName": "Rule Name value",
        "ruleDescription": "Rule Description value",
        "ruleVersion": "Rule Version value",
        "ruleSeverity": "Rule Severity value"
      }
    },
    "simpleSettingValueTemplate": {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationStringSettingValueTemplate",
      "settingValueTemplateId": "Setting Value Template Id value",
      "defaultValue": {
        "@odata.type": "microsoft.graph.deviceManagementConfigurationStringSettingValueConstantDefaultTemplate",
        "constantValue": "Constant Value value"
      }
    }
  }
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 1359

{
  "@odata.type": "#microsoft.graph.deviceManagementConfigurationSettingTemplate",
  "id": "203fd028-d028-203f-28d0-3f2028d03f20",
  "settingInstanceTemplate": {
    "@odata.type": "microsoft.graph.deviceManagementConfigurationSimpleSettingInstanceTemplate",
    "settingInstanceTemplateId": "Setting Instance Template Id value",
    "settingDefinitionId": "Setting Definition Id value",
    "isRequired": true,
    "auditRuleInformation": {
      "@odata.type": "microsoft.graph.deviceManagementAuditPowerShellRuleDetail",
      "auditType": "registry",
      "auditRuleMetadata": {
        "@odata.type": "microsoft.graph.deviceManagementAuditRuleMetadata",
        "metadataType": "stig",
        "ruleId": "Rule Id value",
        "ruleName": "Rule Name value",
        "ruleDescription": "Rule Description value",
        "ruleVersion": "Rule Version value",
        "ruleSeverity": "Rule Severity value"
      }
    },
    "simpleSettingValueTemplate": {
      "@odata.type": "microsoft.graph.deviceManagementConfigurationStringSettingValueTemplate",
      "settingValueTemplateId": "Setting Value Template Id value",
      "defaultValue": {
        "@odata.type": "microsoft.graph.deviceManagementConfigurationStringSettingValueConstantDefaultTemplate",
        "constantValue": "Constant Value value"
      }
    }
  }
}
```