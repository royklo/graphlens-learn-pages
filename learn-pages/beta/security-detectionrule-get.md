---
updated_at: 2026-12-17T00:35:00.0000000Z
---

# Get detectionRule - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of a [detectionRule](resources/security-detectionrule) object.

With custom detections, you can proactively monitor for and respond to various events and system states, including suspected breach activity and misconfigured assets in your organization's network. Custom detection rules, which are written in [Kusto query language (KQL)](/en-us/azure/data-explorer/kusto/query/), automatically trigger [alerts](resources/security-alert) and automated actions when events occur that match a KQL query.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CustomDetection.Read.All | CustomDetection.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CustomDetection.Read.All | CustomDetection.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a role that grants the permissions required for this operation. Custom detection rules use the Microsoft Defender XDR Unified role-based access control (RBAC) model. The following [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) are supported:

- **Security Reader**
- **Global Reader**
- **Security Operator**
- **Security Administrator**

Additional workload-specific read permissions might be required to view rules that target data from specific Defender workloads (for example, Defender for Endpoint, Defender for Office 365). For more information, see [Microsoft Defender XDR Unified RBAC](/en-us/defender-xdr/manage-rbac).

## HTTP request

```http
GET /security/rules/detectionRules/{detectionRuleId}
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.security.detectionRule](resources/security-detectionrule) object in the response body.

The **detectionAction**/**alertTemplate**/**entityMappings** property preserves the configured query-column names, including multiple identifiers on the same mapping object. It doesn't return identifier values extracted from query results.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/security/rules/detectionRules/office-encoded-powershell
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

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
    "frequency": "PT1H"
  },
  "detectionAction": {
    "alertTemplate": {
      "title": "Suspicious encoded PowerShell from Office",
      "description": "An Office app launched an encoded PowerShell command, which may indicate phishing-driven code execution.",
      "severity": "high",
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

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-detectionrule-get?view=graph-rest-1.0&accept=text/markdown)
