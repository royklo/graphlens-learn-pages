---
ms.date: 2024-10-22T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List alertConfigurations - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.healthMonitoring

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the Microsoft Entra health monitoring [alertConfiguration](resources/healthmonitoring-alertconfiguration) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | HealthMonitoringAlertConfig.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | HealthMonitoringAlertConfig.Read.All | Not available. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Security Administrator
- Security Operator
- Security Reader
- Helpdesk Administrator
- Reports Reader

## HTTP request

```http
GET /reports/healthMonitoring/alertConfigurations
```

## Optional query parameters

This method supports the `$count`, `$filter`, `$select`, and `$top`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. `$skip` isn't supported. The default and maximum page sizes are 100 alert objects.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [alertConfiguration](resources/healthmonitoring-alertconfiguration) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/healthMonitoring/alertConfigurations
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#reports/healthMonitoring/alertConfigurations",
  "value": [
    {
      "id": "mfaSignInFailure",
      "emailNotificationConfigurations": [
        {
            "groupId": "c5140914-9507-4180-b60c-04d5ec5eddcb",
            "isEnabled": true
        }
      ]
    },
    {
      "id": "managedDeviceSignInFailure",
      "emailNotificationConfigurations": [
        {
            "groupId": "c5140914-9507-4180-b60c-04d5ec5eddcb",
            "isEnabled": false
        }
      ]
    }
  ]
}
```