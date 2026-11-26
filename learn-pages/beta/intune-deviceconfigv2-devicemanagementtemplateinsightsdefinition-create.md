---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Create deviceManagementTemplateInsightsDefinition - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Create a new [deviceManagementTemplateInsightsDefinition](resources/intune-deviceconfigv2-devicemanagementtemplateinsightsdefinition) object.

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
POST /deviceManagement/templateInsights
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the deviceManagementTemplateInsightsDefinition object.

The following table shows the properties that are required when you create the deviceManagementTemplateInsightsDefinition.

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of Templateinsights document. |
| settingInsights | [deviceManagementSettingInsightsDefinition](resources/intune-deviceconfigv2-devicemanagementsettinginsightsdefinition) collection | Setting insights in a template |

## Response

If successful, this method returns a `201 Created` response code and a [deviceManagementTemplateInsightsDefinition](resources/intune-deviceconfigv2-devicemanagementtemplateinsightsdefinition) object in the response body.

## Example

### Request

Here is an example of the request.

```http
POST https://graph.microsoft.com/beta/deviceManagement/templateInsights
Content-type: application/json
Content-length: 28431

{
  "@odata.type": "#microsoft.graph.deviceManagementTemplateInsightsDefinition",
  "settingInsights": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingInsightsDefinition",
      "settingDefinitionId": "Setting Definition Id value",
      "settingInsight": {
        "@odata.type": "microsoft.graph.deviceManagementConfigurationGroupSettingValue",
        "settingValueTemplateReference": {
          "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
          "settingValueTemplateId": "Setting Value Template Id value",
          "useTemplateDefault": true
        },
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
                                                                          "settingValueTemplateReference": null,
                                                                          "value": "Value value",
                                                                          "children": null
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
          }
        ]
      }
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 28480

{
  "@odata.type": "#microsoft.graph.deviceManagementTemplateInsightsDefinition",
  "id": "6d358d0a-8d0a-6d35-0a8d-356d0a8d356d",
  "settingInsights": [
    {
      "@odata.type": "microsoft.graph.deviceManagementSettingInsightsDefinition",
      "settingDefinitionId": "Setting Definition Id value",
      "settingInsight": {
        "@odata.type": "microsoft.graph.deviceManagementConfigurationGroupSettingValue",
        "settingValueTemplateReference": {
          "@odata.type": "microsoft.graph.deviceManagementConfigurationSettingValueTemplateReference",
          "settingValueTemplateId": "Setting Value Template Id value",
          "useTemplateDefault": true
        },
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
                                                                          "settingValueTemplateReference": null,
                                                                          "value": "Value value",
                                                                          "children": null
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
          }
        ]
      }
    }
  ]
}
```