---
ms.date: 2026-01-19T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# Create configurationMonitor - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [configurationMonitor](resources/configurationmonitor) object that runs periodically in the background at a scheduled frequency to detect configuration drift in `monitorOnly` mode, or applies a desired-state baseline once in `applyOnce` mode.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ConfigurationMonitoring.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ConfigurationMonitoring.ReadWrite.All | Not available. |

Creating an `applyOnce` monitor supports delegated permissions only. In addition to the calling app's delegated `ConfigurationMonitoring.ReadWrite.All` permission, the TCM service principal needs delegated permissions for the target workloads, and the signed-in user needs the appropriate resource-management roles. See [Set up permissions for remediation and applyOnce](/en-us/graph/utcm-authentication-setup#set-up-permissions-for-remediation-and-applyonce-preview).

For `applyOnce`, the service stores delegated tokens until the background job runs. Microsoft Purview Customer Key can provide additional encryption through a multi-workload data encryption policy. See [Token storage and Customer Key](/en-us/graph/utcm-authentication-setup).

## HTTP request

```http
POST /admin/configurationManagement/configurationMonitors
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [configurationMonitor](resources/configurationmonitor) object.

You can specify the following properties when you create a **configurationMonitor**.

| Property | Type | Description |
| --- | --- | --- |
| baseline | [configurationBaseline](resources/configurationbaseline) | The desired-state baseline. Required for an inline-baseline monitor. For a template in the same tenant, supply **template** instead; the service copies the version's baseline. |
| description | String | User-friendly description of the monitor given by the user. Optional. |
| displayName | String | User-friendly name given by the user to the monitor. Required. |
| mode | monitorMode | The monitor mode. The possible values are: `monitorOnly`, `applyOnce`, `unknownFutureValue`. Optional; defaults to `monitorOnly`. |
| parameters | [openComplexDictionaryType](resources/opencomplexdictionarytype) | Key-value pairs that contain the values of parameters which might be used in the baseline. Optional. |
| status | monitorStatus | The status of the monitor. Set to `active` to enable execution. Optional; defaults to `active`. |
| template | [configurationTemplateVersion](resources/configurationtemplateversion) | The template reference, supplied inline with **templateId** and **version**. Optional; use instead of **baseline** for a template in the same tenant. Use `latest` to resolve the highest-numbered version when the monitor is created. |

An active `applyOnce` monitor runs in the background on behalf of the signed-in administrator and then becomes inactive. Its result reports the outcome of the run. Template-linked monitors remain pinned to the resolved version when a newer version is created.

## Response

If successful, this method returns a `201 Created` response code and a [configurationMonitor](resources/configurationmonitor) object in the response body.

## Examples

### Example 1: Create a monitoring-only monitor

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/admin/configurationManagement/configurationMonitors
Content-Type: application/json

{
  "displayName": "Demo Monitor",
  "description": "This is a Demo Monitor",
  "baseline": {
    "displayName": "Demo Baseline",
    "description": "This is a baseline with resources SharedMailbox, AcceptedDomain and MailContact",
    "resources": [
      {
        "displayName": "TestSharedMailbox Resource",
        "resourceType": "microsoft.exchange.sharedmailbox",
        "properties": {
          "DisplayName": "TestSharedMailbox",
          "Alias": "testSharedMailbox",
          "Identity": "TestSharedMailbox",
          "Ensure": "Present",
          "PrimarySmtpAddress": "testSharedMailbox@contoso.onmicrosoft.com",
          "EmailAddresses": [
            "abc@contoso.onmicrosoft.com"
          ]
        },
        "resourceVersion": 0
      },
      {
        "displayName": "Accepted Domain",
        "resourceType": "microsoft.exchange.accepteddomain",
        "properties": {
          "Identity": "contoso.onmicrosoft.com",
          "DomainType": "InternalRelay",
          "Ensure": "Present"
        },
        "resourceVersion": 0
      },
      {
        "displayName": "Mail Contact Resource",
        "resourceType": "microsoft.exchange.mailcontact",
        "properties": {
          "Name": "Chris",
          "DisplayName": "Chris",
          "ExternalEmailAddress": "SMTP:chris@fabrikam.com",
          "Alias": "Chrisa",
          "Ensure": "Present"
        },
        "resourceVersion": 0
      }
    ]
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

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#admin/configurationManagement/configurationMonitors/$entity",
  "id": "f1b46220-74af-4347-9ac7-89fe17d57bd7",
  "displayName": "Monitor for EXO100",
  "description": "This is a Monitor with EXO resources",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "status": "active",
  "monitorRunFrequencyInHours": 6,
  "mode": "monitorOnly",
  "createdDateTime": "2025-03-24T09:00:44.0028541Z",
  "lastModifiedDateTime": "2025-03-24T09:00:44.0398641Z",
  "createdBy": {
    "user": {
      "id": "ad14b3c8-e4db-4896-a963-3f420272d085",
      "displayName": "MOD Administrator"
    },
    "application": {
      "id": null,
      "displayName": null
    }
  },
  "parameters": {},
  "runningOnBehalfOf": {
    "user": {
      "id": "44444444-5555-6666-7777-888888888888",
      "displayName": "Contoso Administrator"
    }
  },
  "templateOwnerTenantId": null
}
```

### Example 2: Apply a baseline once

The request applies the baseline in a background job using the signed-in administrator's permissions. The monitor becomes inactive after execution. This example requires delegated workload permissions in addition to the Graph API permission.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/admin/configurationManagement/configurationMonitors
Content-Type: application/json

{
  "displayName": "Apply Microsoft Entra security defaults",
  "mode": "applyOnce",
  "status": "active",
  "baseline": {
    "displayName": "Microsoft Entra security defaults baseline",
    "resources": [
      {
        "displayName": "Security defaults",
        "resourceType": "microsoft.entra.securitydefaults",
        "resourceVersion": 0,
        "properties": {
          "IsSingleInstance": "Yes",
          "IsEnabled": true
        }
      }
    ]
  }
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.configurationMonitor",
  "id": "22222222-3333-4444-5555-666666666666",
  "displayName": "Apply Microsoft Entra security defaults",
  "mode": "applyOnce",
  "status": "active",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "runningOnBehalfOf": {
    "user": {
      "id": "44444444-5555-6666-7777-888888888888",
      "displayName": "Contoso Administrator"
    }
  },
  "templateOwnerTenantId": null
}
```

### Example 3: Create a monitor from a template

For a template in the same tenant, omit **baseline** and supply the template identifier and version. The service copies the baseline from that version. The monitor remains pinned to this version when a newer version is added.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/admin/configurationManagement/configurationMonitors
Content-Type: application/json

{
  "displayName": "Monitor from Exchange template",
  "template": {
    "templateId": "11111111-2222-3333-4444-555555555555",
    "version": "1"
  }
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.configurationMonitor",
  "id": "22222222-3333-4444-5555-666666666666",
  "displayName": "Monitor from Exchange template",
  "mode": "monitorOnly",
  "status": "active",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "templateOwnerTenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/configurationmanagement-post-configurationmonitors?view=graph-rest-1.0&accept=text/markdown)
