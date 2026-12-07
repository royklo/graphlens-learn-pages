---
ms.date: 2026-01-19T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# List configurationDrifts - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [configurationDrift](resources/configurationdrift) objects and their properties.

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

```http
GET /admin/configurationManagement/configurationDrifts
```

## Optional query parameters

This method supports the `$select`, `$filter`, `$orderBy`, and `$top` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [configurationDrift](resources/configurationdrift) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/configurationManagement/configurationDrifts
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#admin/configurationManagement/configurationDrifts",
  "@microsoft.graph.tips": "Use $select to choose only the properties your app needs, as this can lead to performance improvements. For example: GET admin/configurationManagement/configurationDrifts?$select=baselineResourceDisplayName,driftedProperties",
  "value": [
    {
      "id": "4e808e99-7f60-4194-8294-02ede71effd8",
      "monitorId": "b166c9cb-db29-438b-95fb-247da1dc72c3",
      "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "resourceType": "microsoft.exchange.accepteddomain",
      "baselineResourceDisplayName": "Accepted Domain",
      "firstReportedDateTime": "2024-12-12T09:00:57.4830642Z",
      "status": "active",
      "resourceInstanceIdentifier": {
        "Identity": "contoso.onmicrosoft.com"
      },
      "driftedProperties": [
        {
          "propertyName": "Ensure",
          "currentValue": "Absent",
          "desiredValue": "Present"
        }
      ],
      "resourceVersion": 0
    },
    {
      "id": "f30f8d6b-ea1e-4e1e-995e-341735ea01f4",
      "monitorId": "b166c9cb-db29-438b-95fb-247da1dc72c3",
      "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "resourceType": "microsoft.exchange.accepteddomain",
      "baselineResourceDisplayName": "Accepted Domain",
      "firstReportedDateTime": "2024-12-12T06:00:39.2072475Z",
      "status": "active",
      "resourceInstanceIdentifier": {
        "Identity": "contoso.onmicrosoft.com"
      },
      "driftedProperties": [
        {
          "propertyName": "Ensure",
          "currentValue": "Absent",
          "desiredValue": "Present"
        }
      ],
      "resourceVersion": 0
    },
    {
      "id": "9d43b643-71ab-4415-8d98-ca28c7cf0df4",
      "monitorId": "69b6b9ba-20c9-4ffb-beef-263c07063222",
      "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "resourceType": "microsoft.exchange.mailcontact",
      "baselineResourceDisplayName": "Mail Contact Resource",
      "firstReportedDateTime": "2024-12-12T06:00:38.1402661Z",
      "status": "active",
      "resourceInstanceIdentifier": {
        "Name": "Chris"
      },
      "driftedProperties": [
        {
          "propertyName": "Ensure",
          "currentValue": "Absent",
          "desiredValue": "Present"
        }
      ],
      "resourceVersion": 0
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/configurationmanagement-list-configurationdrifts?view=graph-rest-1.0&accept=text/markdown)
