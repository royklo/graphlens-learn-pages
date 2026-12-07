---
ms.date: 2026-11-02T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# List configurationTemplates - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [configurationTemplate](resources/configurationtemplate) objects and their properties.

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
GET /admin/configurationManagement/configurationTemplates
```

## Optional query parameters

This method supports `$count`, `$expand`, `$filter`, `$orderby`, `$select`, `$skip`, and `$top`. Filtering is supported on **tenantId** and **createdDateTime**; ordering is supported only on **createdDateTime**. For example, use `$filter=createdDateTime ge 2026-10-01T00:00:00Z&$orderby=createdDateTime desc`. Use `$expand=versions($expand=baseline)` to include versions and their baselines. `$search` isn't supported. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [configurationTemplate](resources/configurationtemplate) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/admin/configurationManagement/configurationTemplates?$filter=createdDateTime ge 2026-10-01T00:00:00Z&$orderby=createdDateTime desc
```

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.configurationTemplate",
      "id": "11111111-2222-3333-4444-555555555555",
      "displayName": "Exchange organization template",
      "description": "Desired organization configuration for Contoso.",
      "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "createdDateTime": "2026-11-02T09:00:00Z",
      "lastModifiedDateTime": "2026-11-02T09:00:00Z"
    },
    {
      "@odata.type": "#microsoft.graph.configurationTemplate",
      "id": "22222222-3333-4444-5555-666666666666",
      "displayName": "Authentication methods template",
      "description": "Desired authentication method configuration for Contoso.",
      "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "createdDateTime": "2026-11-01T09:00:00Z",
      "lastModifiedDateTime": "2026-11-01T09:00:00Z"
    }
  ]
}
```