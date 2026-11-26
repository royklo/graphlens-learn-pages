---
ms.date: 2026-03-18T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 22750f6ff817fc0422906dab77de2c33619a4e12
---

# Get configurationMonitor - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get the properties and relationships of a [configurationMonitor](resources/configurationmonitor) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |

## HTTP request

```http
GET /admin/configurationManagement/configurationMonitors/{configurationMonitorId}
```

## Optional query parameters

This method supports the `$select` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [configurationMonitor](resources/configurationmonitor) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/v1.0/admin/configurationManagement/configurationMonitors/b166c9cb-db29-438b-95fb-247da1dc72c3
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
  "value": {
    "id": "fe082480-bdc2-a90c-25f8-4c7fb2fe2f81",
    "inactivationReason": null,
    "displayName": "Demo Monitor",
    "description": "This is a demo monitor.",
    "tenantId": "96bf81b4-2694-42bb-9204-70081135ca61",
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
      "TenantId": "2fcf1c68-b412-4c85-bfb2-cb20152a6843"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/configurationmonitor-get?view=graph-rest-beta&accept=text/markdown)
