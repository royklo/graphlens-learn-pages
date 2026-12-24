---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Create detectionRule - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [detectionRule](resources/security-detectionrule) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CustomDetection.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CustomDetection.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a role that grants the permissions required for this operation. Custom detection rules use the Microsoft Defender XDR Unified role-based access control (RBAC) model. The following roles are supported:

- **Detection tuning (Manage)** - A [Microsoft Defender XDR Unified RBAC](/en-us/defender-xdr/custom-permissions-details) permission that grants manage access to detections in the Microsoft Defender portal, including custom detections, alert tuning, and threat indicators of compromise.
- **Security Administrator** - A [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json#security-administrator) that grants manage permissions across Microsoft Defender portals and services.
- **Security Operator** - A [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json#security-operator). Sufficient for managing custom detection rules only when role-based access control is turned off in Microsoft Defender for Endpoint. If RBAC is configured, the **Manage Security Settings** permission for Defender for Endpoint is also required.

Additional workload-specific permissions might be required to manage rules that target data from specific Defender workloads (for example, Defender for Endpoint, Defender for Office 365). For more information, see [Required permissions for managing custom detections](/en-us/defender-xdr/custom-detection-rules#required-permissions-for-managing-custom-detections).

## HTTP request

```http
POST /security/rules/detectionRules
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.security.detectionRule](resources/security-detectionrule) object.

You can specify the following properties and relationships when creating a **detectionRule**.

| Property | Type | Description |
| --- | --- | --- |
| description | String | A user-supplied description of the detection rule. Optional. |
| detectionAction | [microsoft.graph.security.detectionAction](resources/security-detectionaction) | The actions taken when a detection is made by this rule, including the alert that is created and any automated response actions. Optional. |
| displayName | String | The display name of the rule. Required. |
| id | String | The client-provided unique identifier of the rule. Required. |
| isEnabled | Boolean | **Deprecated.** Use **status** instead. The `isEnabled` property will be removed from this resource on 2026-10-01. Optional. |
| queryCondition | [microsoft.graph.security.queryCondition](resources/security-querycondition) | The advanced hunting query that defines the detection logic of this rule. Required. |
| schedule | [microsoft.graph.security.ruleSchedule](resources/security-ruleschedule) | The triggering schedule of this rule. Required. |
| status | [microsoft.graph.security.detectionRuleStatus](resources/enums-security#detectionrulestatus-values) | The current run status of the rule. The possible values are: `enabled`, `disabled`, `autoDisabled`, `unknownFutureValue`. Required. |

Set **schedule**/**lookback** to control how far back each scheduled run reads events. If omitted, the service derives the lookback from **schedule**/**frequency**. Set **detectionAction**/**alertTemplate**/**eventGroupingKind** to `singleAlert` to group matching events from one scheduled execution into a single alert. Omitting the grouping setting preserves the default `alertPerEvent` behavior.

Set **detectionAction**/**alertTemplate**/**entityMappings** to map query-result columns to alert entities. Each property value is a column name, not a literal identifier. Set multiple properties on one mapping object to identify and enrich the same entity, and ensure the query returns every mapped column. Each mapping must satisfy a supported [identifier group](resources/security-entitymapping) for its type.

Set **detectionAction**/**incidentConfiguration**/**alertGroupingConfiguration** to configure custom grouping of alerts generated by the rule. Custom alert grouping and automatic incident correlation can be configured independently.

Set **detectionAction**/**organizationalScope**/**logAnalyticsWorkspaceIds** to target a specific Microsoft Sentinel Log Analytics workspace for Sentinel or mixed queries. Currently, at most one workspace ID GUID is supported. If omitted during creation for a Sentinel or mixed query, the rule defaults to the tenant's primary workspace. For Microsoft Defender XDR-only queries, any supplied workspace ID is ignored.

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.security.detectionRule](resources/security-detectionrule) object in the response body.

## Examples

### Example 1: Create a rule with DNS, registry key, Teams message, and AI agent mappings

The following example maps query result columns to several entity types while retaining a host mapping. Every `*Column` value names a column projected by the query. The query illustrates the mapping configuration; adjust the detection logic and the fields extracted from **AdditionalFields** for your data.

#### Request

```http
POST https://graph.microsoft.com/beta/security/rules/detectionRules
Content-Type: application/json

{
  "displayName": "Related entity investigation",
  "status": "enabled",
  "queryCondition": {
    "queryText": "DeviceEvents | extend AdditionalFields = parse_json(AdditionalFields) | where isnotempty(AdditionalFields.AgentId) | project Timestamp, DeviceId, ReportId, DomainName = tostring(AdditionalFields.DomainName), ResolvedIp = tostring(AdditionalFields.ResolvedIp), RegistryHive = tostring(AdditionalFields.RegistryHive), RegistryKey = tostring(AdditionalFields.RegistryKey), SourceId = tostring(AdditionalFields.SourceId), ChatThreadId = tostring(AdditionalFields.ChatThreadId), MessageId = tostring(AdditionalFields.MessageId), Subject = tostring(AdditionalFields.Subject), DeliveryAction = tostring(AdditionalFields.DeliveryAction), DeliveryLocation = tostring(AdditionalFields.DeliveryLocation), SenderEmailAddress = tostring(AdditionalFields.SenderEmailAddress), AgentId = tostring(AdditionalFields.AgentId), Platform = tostring(AdditionalFields.Platform), AgentIdType = tostring(AdditionalFields.AgentIdType), AgentName = tostring(AdditionalFields.AgentName), TenantId = tostring(AdditionalFields.TenantId), Vendor = tostring(AdditionalFields.Vendor), Instructions = tostring(AdditionalFields.Instructions)"
  },
  "schedule": {
    "frequency": "PT1H"
  },
  "detectionAction": {
    "alertTemplate": {
      "title": "Related entity investigation",
      "description": "Investigate the entities associated with the matching event.",
      "severity": "medium",
      "tactics": [],
      "entityMappings": {
        "hosts": [
          { "deviceIdColumn": "DeviceId" }
        ],
        "dns": [
          { "domainNameColumn": "DomainName", "ipAddressColumn": "ResolvedIp" }
        ],
        "registryKeys": [
          { "hiveColumn": "RegistryHive", "keyColumn": "RegistryKey" }
        ],
        "teamsMessages": [
          {
            "teamsMessageSourceIdColumn": "SourceId",
            "threadIdColumn": "ChatThreadId",
            "messageIdColumn": "MessageId",
            "subjectColumn": "Subject",
            "deliveryActionColumn": "DeliveryAction",
            "deliveryLocationColumn": "DeliveryLocation",
            "senderFromAddressColumn": "SenderEmailAddress"
          }
        ],
        "aiAgents": [
          {
            "agentIdColumn": "AgentId",
            "hostingPlatformTypeColumn": "Platform",
            "agentIdTypeColumn": "AgentIdType",
            "agentNameColumn": "AgentName",
            "tenantIdColumn": "TenantId",
            "vendorColumn": "Vendor",
            "instructionsColumn": "Instructions"
          }
        ]
      }
    }
  }
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here is shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.detectionRule",
  "id": "entity-investigation",
  "detectionAction": {
    "alertTemplate": {
      "entityMappings": {
        "hosts": [
          { "deviceIdColumn": "DeviceId" }
        ],
        "dns": [
          { "domainNameColumn": "DomainName", "ipAddressColumn": "ResolvedIp" }
        ],
        "registryKeys": [
          { "hiveColumn": "RegistryHive", "keyColumn": "RegistryKey" }
        ],
        "teamsMessages": [
          {
            "teamsMessageSourceIdColumn": "SourceId",
            "threadIdColumn": "ChatThreadId",
            "messageIdColumn": "MessageId",
            "subjectColumn": "Subject",
            "deliveryActionColumn": "DeliveryAction",
            "deliveryLocationColumn": "DeliveryLocation",
            "senderFromAddressColumn": "SenderEmailAddress"
          }
        ],
        "aiAgents": [
          {
            "agentIdColumn": "AgentId",
            "hostingPlatformTypeColumn": "Platform",
            "agentIdTypeColumn": "AgentIdType",
            "agentNameColumn": "AgentName",
            "tenantIdColumn": "TenantId",
            "vendorColumn": "Vendor",
            "instructionsColumn": "Instructions"
          }
        ]
      }
    }
  }
}
```

### Example 2: Create a rule with custom alert grouping

#### Request

The following example creates a rule that runs hourly, evaluates a four-hour query lookback window, groups matching events from each execution into a single alert, and groups generated alerts by selected entities and alert fields. It maps multiple host and process identifiers to the same entities and includes the file directory for enrichment.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/rules/detectionRules
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.detectionRule",
  "id": "office-encoded-powershell",
  "displayName": "Suspicious encoded PowerShell from Office",
  "description": "Detects encoded PowerShell processes launched by Office applications, a common phishing payload pattern.",
  "status": "enabled",
  "queryCondition": {
    "queryText": "DeviceProcessEvents | where InitiatingProcessFileName in~ ('winword.exe','excel.exe','outlook.exe') | where FileName == 'powershell.exe' | where ProcessCommandLine has '-enc' | extend ShortHostName = tostring(split(DeviceName, '.')[0]) | project Timestamp, DeviceId, ReportId, AccountName, AccountDomain, AccountSid, DeviceName, ShortHostName, FileName, FolderPath, SHA1, SHA256, ProcessId, ProcessCommandLine"
  },
  "schedule": {
    "frequency": "PT1H",
    "lookback": "PT4H"
  },
  "detectionAction": {
    "alertTemplate": {
      "title": "Suspicious encoded PowerShell from Office",
      "description": "An Office app launched an encoded PowerShell command, which may indicate phishing-driven code execution.",
      "severity": "high",
      "eventGroupingKind": "singleAlert",
      "recommendedActions": "Investigate the parent Office document, isolate the device, and review the user's recent email activity.",
      "entityMappings": {
        "accounts": [
          {
            "nameColumn": "AccountName",
            "ntDomainColumn": "AccountDomain",
            "sidColumn": "AccountSid"
          }
        ],
        "hosts": [
          {
            "deviceIdColumn": "DeviceId",
            "fullNameColumn": "DeviceName",
            "nameColumn": "ShortHostName"
          }
        ],
        "files": [
          {
            "directoryColumn": "FolderPath",
            "nameColumn": "FileName",
            "sha1Column": "SHA1",
            "sha256Column": "SHA256"
          }
        ],
        "processes": [
          {
            "commandLineColumn": "ProcessCommandLine",
            "idColumn": "ProcessId",
            "sha1Column": "SHA1"
          }
        ]
      },
      "tactics": [
        {
          "tactic": "Execution",
          "techniques": [
            {
              "technique": "T1059.001"
            }
          ]
        }
      ]
    },
    "incidentConfiguration": {
      "isExcludedFromIncidentCorrelation": false,
      "alertGroupingConfiguration": {
        "isEnabled": true,
        "lookbackDuration": "PT5H",
        "matchingMethod": "selected",
        "groupByEntities": "machine, user",
        "groupByAlertFields": "displayName, severity",
        "groupByCustomFields": [
          "applicationName"
        ]
      }
    }
  }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: https://graph.microsoft.com/beta/security/rules/detectionRules/office-encoded-powershell

{
  "@odata.type": "#microsoft.graph.security.detectionRule",
  "id": "office-encoded-powershell",
  "displayName": "Suspicious encoded PowerShell from Office",
  "description": "Detects encoded PowerShell processes launched by Office applications, a common phishing payload pattern.",
  "status": "enabled",
  "createdBy": "alice@contoso.com",
  "createdDateTime": "2026-05-25T10:15:00Z",
  "lastModifiedBy": "alice@contoso.com",
  "lastModifiedDateTime": "2026-05-25T10:15:00Z",
  "queryCondition": {
    "queryText": "DeviceProcessEvents | where InitiatingProcessFileName in~ ('winword.exe','excel.exe','outlook.exe') | where FileName == 'powershell.exe' | where ProcessCommandLine has '-enc' | extend ShortHostName = tostring(split(DeviceName, '.')[0]) | project Timestamp, DeviceId, ReportId, AccountName, AccountDomain, AccountSid, DeviceName, ShortHostName, FileName, FolderPath, SHA1, SHA256, ProcessId, ProcessCommandLine"
  },
  "schedule": {
    "frequency": "PT1H",
    "lookback": "PT4H"
  },
  "detectionAction": {
    "alertTemplate": {
      "title": "Suspicious encoded PowerShell from Office",
      "description": "An Office app launched an encoded PowerShell command, which may indicate phishing-driven code execution.",
      "severity": "high",
      "eventGroupingKind": "singleAlert",
      "recommendedActions": "Investigate the parent Office document, isolate the device, and review the user's recent email activity.",
      "entityMappings": {
        "accounts": [
          {
            "nameColumn": "AccountName",
            "ntDomainColumn": "AccountDomain",
            "sidColumn": "AccountSid"
          }
        ],
        "hosts": [
          {
            "deviceIdColumn": "DeviceId",
            "fullNameColumn": "DeviceName",
            "nameColumn": "ShortHostName"
          }
        ],
        "files": [
          {
            "directoryColumn": "FolderPath",
            "nameColumn": "FileName",
            "sha1Column": "SHA1",
            "sha256Column": "SHA256"
          }
        ],
        "processes": [
          {
            "commandLineColumn": "ProcessCommandLine",
            "idColumn": "ProcessId",
            "sha1Column": "SHA1"
          }
        ]
      },
      "tactics": [
        {
          "tactic": "Execution",
          "techniques": [
            {
              "technique": "T1059.001"
            }
          ]
        }
      ]
    },
    "automatedActions": {
      "isolateDevices": [
        {
          "deviceIdColumn": "DeviceId",
          "isolationType": "full"
        }
      ],
      "initiateInvestigations": [
        {
          "deviceIdColumn": "DeviceId"
        }
      ]
    },
    "incidentConfiguration": {
      "isExcludedFromIncidentCorrelation": false,
      "alertGroupingConfiguration": {
        "isEnabled": true,
        "lookbackDuration": "PT5H",
        "matchingMethod": "selected",
        "groupByEntities": "machine, user",
        "groupByAlertFields": "displayName, severity",
        "groupByCustomFields": [
          "applicationName"
        ]
      }
    }
  }
}
```

### Example 3: Create a rule targeting a specific Microsoft Sentinel Log Analytics workspace

#### Request

The following example creates a custom detection rule for a Microsoft Sentinel query and binds it to a specific Log Analytics workspace by using **organizationalScope**/**logAnalyticsWorkspaceIds**.

```http
POST https://graph.microsoft.com/beta/security/rules/detectionRules
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.detectionRule",
  "id": "sentinel-failed-logons-secondary-ws",
  "displayName": "Repeated failed Windows logons",
  "description": "Detects repeated failed logon attempts in a secondary Microsoft Sentinel Log Analytics workspace.",
  "status": "enabled",
  "queryCondition": {
    "queryText": "SecurityEvent | where EventID == 4625 | summarize FailedLogons = count() by Account, Computer, bin(TimeGenerated, 1h) | where FailedLogons >= 10"
  },
  "schedule": {
    "frequency": "PT1H"
  },
  "detectionAction": {
    "organizationalScope": {
      "logAnalyticsWorkspaceIds": [
        "11111111-2222-3333-4444-555555555555"
      ]
    },
    "alertTemplate": {
      "title": "Repeated failed Windows logons",
      "description": "Multiple failed logon attempts were observed on a host within one hour.",
      "severity": "medium"
    }
  }
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: https://graph.microsoft.com/beta/security/rules/detectionRules/sentinel-failed-logons-secondary-ws

{
  "@odata.type": "#microsoft.graph.security.detectionRule",
  "id": "sentinel-failed-logons-secondary-ws",
  "displayName": "Repeated failed Windows logons",
  "description": "Detects repeated failed logon attempts in a secondary Microsoft Sentinel Log Analytics workspace.",
  "status": "enabled",
  "createdBy": "alice@contoso.com",
  "createdDateTime": "2026-12-15T10:15:00Z",
  "lastModifiedBy": "alice@contoso.com",
  "lastModifiedDateTime": "2026-12-15T10:15:00Z",
  "queryCondition": {
    "queryText": "SecurityEvent | where EventID == 4625 | summarize FailedLogons = count() by Account, Computer, bin(TimeGenerated, 1h) | where FailedLogons >= 10"
  },
  "schedule": {
    "frequency": "PT1H"
  },
  "detectionAction": {
    "organizationalScope": {
      "logAnalyticsWorkspaceIds": [
        "11111111-2222-3333-4444-555555555555"
      ]
    },
    "alertTemplate": {
      "title": "Repeated failed Windows logons",
      "description": "Multiple failed logon attempts were observed on a host within one hour.",
      "severity": "medium"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-rulesroot-post-detectionrules?view=graph-rest-1.0&accept=text/markdown)
