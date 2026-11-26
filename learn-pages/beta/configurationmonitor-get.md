---
ms.date: 2026-01-19T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# Get configurationMonitor - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the properties and relationships of a [configurationMonitor](resources/configurationmonitor) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |

## HTTP request

To get the details of any particular monitor:

```http
GET /admin/configurationManagement/configurationMonitors/{configurationMonitorId}
```

> 
> **Note:** Replace `configurationMonitorId` with the monitor ID for which you want to get the details.

## Optional query parameters

This method supports the `$select` and `$expand` OData query parameters. Use `$expand=template` to retrieve a referenced template version in the same tenant. For a template owned by another tenant, use `$expand=template($select=version,templateId)`; full cross-tenant template expansion isn't supported. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [configurationMonitor](resources/configurationmonitor) object in the response body.

## Examples

### Example 1: Get a monitor

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/configurationManagement/configurationMonitors/b166c9cb-db29-438b-95fb-247da1dc72c3
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "fe082480-bdc2-a90c-25f8-4c7fb2fe2f81",
  "inactivationReason": null,
  "displayName": "Demo Monitor",
  "description": "This is a demo monitor.",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "status": "active",
  "monitorRunFrequencyInHours": 6,
  "mode": "monitorOnly",
  "createdBy": {
    "user": {
      "id": "823da47e-fc25-48d8-8b5a-6186c760f0df",
      "displayName": "System Administrator"
    }
  },
  "createdDateTime": "2024-12-12T09:52:18.7982733Z",
  "lastModifiedBy": {
    "user": {
      "id": "823da47e-fc25-48d8-8b5a-6186c760f0df",
      "displayName": "System Administrator"
    }
  },
  "lastModifiedDateTime": "2024-12-12T09:52:18.7982733Z",
  "parameters": {
    "FQDN": "contoso.onmicrosoft.com",
    "TenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"
  },
  "runningOnBehalfOf": {
    "user": {
      "id": "44444444-5555-6666-7777-888888888888",
      "displayName": "Contoso Administrator"
    }
  },
  "templateOwnerTenantId": null
}
```

### Example 2: Expand a same-tenant template reference

#### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/admin/configurationManagement/configurationMonitors/22222222-3333-4444-5555-666666666666?$expand=template
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.configurationMonitor",
  "id": "22222222-3333-4444-5555-666666666666",
  "displayName": "Monitor from Exchange template",
  "mode": "monitorOnly",
  "status": "active",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "templateOwnerTenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "template": {
    "@odata.type": "#microsoft.graph.configurationTemplateVersion",
    "version": "1",
    "templateId": "11111111-2222-3333-4444-555555555555",
    "createdDateTime": "2026-11-02T09:00:00Z"
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/configurationmonitor-get?view=graph-rest-1.0&accept=text/markdown)
