---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# List deviceManagementReusablePolicySettings - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

List properties and relationships of the [deviceManagementReusablePolicySetting](resources/intune-deviceconfigv2-devicemanagementreusablepolicysetting) objects.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All, DeviceManagementEndpointSecurity.Read.All, DeviceManagementEndpointSecurity.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All, DeviceManagementEndpointSecurity.Read.All, DeviceManagementEndpointSecurity.ReadWrite.All |

## HTTP Request

```http
GET /deviceManagement/reusablePolicySettings
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

Do not supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [deviceManagementReusablePolicySetting](resources/intune-deviceconfigv2-devicemanagementreusablepolicysetting) objects in the response body.

## Example

### Request

Here is an example of the request.

```http
GET https://graph.microsoft.com/beta/deviceManagement/reusablePolicySettings
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 28182

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.deviceManagementReusablePolicySetting",
      "id": "7a4f9bd7-9bd7-7a4f-d79b-4f7ad79b4f7a",
      "displayName": "Display Name value",
      "description": "Description value",
      "settingDefinitionId": "Setting Definition Id value",
      "settingInstance": {
        "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
        "settingDefinitionId": "Setting Definition Id value",
        "settingInstanceTemplateReference": {
          "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
          "settingInstanceTemplateId": "Setting Instance Template Id value"
        },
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
        "choiceSettingValue": {
          "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
          "settingValueTemplateReference": {
            "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
            "settingValueTemplateId": "Setting Value Template Id value",
            "useTemplateDefault": true
          },
          "value": "Value value",
          "children": [
            {
              "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
              "settingDefinitionId": "Setting Definition Id value",
              "settingInstanceTemplateReference": {
                "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                "settingInstanceTemplateId": "Setting Instance Template Id value"
              },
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
              "choiceSettingValue": {
                "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                "settingValueTemplateReference": {
                  "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                  "settingValueTemplateId": "Setting Value Template Id value",
                  "useTemplateDefault": true
                },
                "value": "Value value",
                "children": [
                  {
                    "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                    "settingDefinitionId": "Setting Definition Id value",
                    "settingInstanceTemplateReference": {
                      "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                      "settingInstanceTemplateId": "Setting Instance Template Id value"
                    },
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
                    "choiceSettingValue": {
                      "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                      "settingValueTemplateReference": {
                        "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                        "settingValueTemplateId": "Setting Value Template Id value",
                        "useTemplateDefault": true
                      },
                      "value": "Value value",
                      "children": [
                        {
                          "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                          "settingDefinitionId": "Setting Definition Id value",
                          "settingInstanceTemplateReference": {
                            "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                            "settingInstanceTemplateId": "Setting Instance Template Id value"
                          },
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
                          "choiceSettingValue": {
                            "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                            "settingValueTemplateReference": {
                              "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                              "settingValueTemplateId": "Setting Value Template Id value",
                              "useTemplateDefault": true
                            },
                            "value": "Value value",
                            "children": [
                              {
                                "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                "settingDefinitionId": "Setting Definition Id value",
                                "settingInstanceTemplateReference": {
                                  "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                  "settingInstanceTemplateId": "Setting Instance Template Id value"
                                },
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
                                "choiceSettingValue": {
                                  "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                  "settingValueTemplateReference": {
                                    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                    "settingValueTemplateId": "Setting Value Template Id value",
                                    "useTemplateDefault": true
                                  },
                                  "value": "Value value",
                                  "children": [
                                    {
                                      "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                      "settingDefinitionId": "Setting Definition Id value",
                                      "settingInstanceTemplateReference": {
                                        "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                        "settingInstanceTemplateId": "Setting Instance Template Id value"
                                      },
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
                                      "choiceSettingValue": {
                                        "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                        "settingValueTemplateReference": {
                                          "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                          "settingValueTemplateId": "Setting Value Template Id value",
                                          "useTemplateDefault": true
                                        },
                                        "value": "Value value",
                                        "children": [
                                          {
                                            "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                            "settingDefinitionId": "Setting Definition Id value",
                                            "settingInstanceTemplateReference": {
                                              "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                              "settingInstanceTemplateId": "Setting Instance Template Id value"
                                            },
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
                                            "choiceSettingValue": {
                                              "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                              "settingValueTemplateReference": {
                                                "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                                "settingValueTemplateId": "Setting Value Template Id value",
                                                "useTemplateDefault": true
                                              },
                                              "value": "Value value",
                                              "children": [
                                                {
                                                  "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                                  "settingDefinitionId": "Setting Definition Id value",
                                                  "settingInstanceTemplateReference": {
                                                    "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                                    "settingInstanceTemplateId": "Setting Instance Template Id value"
                                                  },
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
                                                  "choiceSettingValue": {
                                                    "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                                    "settingValueTemplateReference": {
                                                      "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                                      "settingValueTemplateId": "Setting Value Template Id value",
                                                      "useTemplateDefault": true
                                                    },
                                                    "value": "Value value",
                                                    "children": [
                                                      {
                                                        "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                                        "settingDefinitionId": "Setting Definition Id value",
                                                        "settingInstanceTemplateReference": {
                                                          "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                                          "settingInstanceTemplateId": "Setting Instance Template Id value"
                                                        },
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
                                                        "choiceSettingValue": {
                                                          "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                                          "settingValueTemplateReference": {
                                                            "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                                            "settingValueTemplateId": "Setting Value Template Id value",
                                                            "useTemplateDefault": true
                                                          },
                                                          "value": "Value value",
                                                          "children": [
                                                            {
                                                              "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                                              "settingDefinitionId": "Setting Definition Id value",
                                                              "settingInstanceTemplateReference": {
                                                                "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                                                "settingInstanceTemplateId": "Setting Instance Template Id value"
                                                              },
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
                                                              "choiceSettingValue": {
                                                                "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                                                "settingValueTemplateReference": {
                                                                  "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                                                  "settingValueTemplateId": "Setting Value Template Id value",
                                                                  "useTemplateDefault": true
                                                                },
                                                                "value": "Value value",
                                                                "children": [
                                                                  {
                                                                    "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                                                    "settingDefinitionId": "Setting Definition Id value",
                                                                    "settingInstanceTemplateReference": {
                                                                      "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingInstanceTemplateReference",
                                                                      "settingInstanceTemplateId": "Setting Instance Template Id value"
                                                                    },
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
                                                                    "choiceSettingValue": {
                                                                      "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingValue",
                                                                      "settingValueTemplateReference": {
                                                                        "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
                                                                        "settingValueTemplateId": "Setting Value Template Id value",
                                                                        "useTemplateDefault": true
                                                                      },
                                                                      "value": "Value value",
                                                                      "children": [
                                                                        {
                                                                          "@odata.type": "microsoft.graph.deviceManagementConfigurationChoiceSettingInstance",
                                                                          "settingDefinitionId": null,
                                                                          "settingInstanceTemplateReference": null,
                                                                          "auditRuleInformation": null,
                                                                          "choiceSettingValue": null
                                                                        }
                                                                      ]
                                                                    }
                                                                  }
                                                                ]
                                                              }
                                                            }
                                                          ]
                                                        }
                                                      }
                                                    ]
                                                  }
                                                }
                                              ]
                                            }
                                          }
                                        ]
                                      }
                                    }
                                  ]
                                }
                              }
                            ]
                          }
                        }
                      ]
                    }
                  }
                ]
              }
            }
          ]
        }
      },
      "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
      "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
      "version": 7,
      "referencingConfigurationPolicyCount": 3
    }
  ]
}
```