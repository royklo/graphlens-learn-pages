---
ms.date: 2026-10-05T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: 183ce6867c9a0193c5000c1a53d2e544815cf002
---

# reportRoot: getSharePointApiUsage - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get aggregated usage data for all applications in a tenant. Specify either a `period` or a `date`, but not both. Optionally filter the results by application ID. Data is returned in CSV format by default, or in JSON format when requested through the `$format` query parameter.

Use the optional **reportType** parameter to choose which usage metrics to return:

- `egressReport` (default) includes usage in MB and request counts.
- `throttlingReport` includes request and throttled request counts.
- `sharePointServicePrioritizationReport` includes total, standard, heavy, billed standard, and billed heavy request counts.

The `sharePointServicePrioritizationReport` is intended for tenants that use SharePoint Service Prioritization. For details about the offering and onboarding, see [SharePoint Service Prioritization](https://aka.ms/spsp).

Each report type must be enabled (onboarded) for the tenant before its data is available. Use [enableApiUsageReport](sharepointreportsettings-enableapiusagereport) to enable a report metric, [disableApiUsageReport](sharepointreportsettings-disableapiusagereport) to disable it, and [List apiUsageReportMetrics](sharepointreportsettings-list-apiusagereportmetrics) to check the enablement status. If you request a report type that isn't enabled for the tenant, this method returns a `403 Forbidden` response with the error code `accessDenied` and the message "Tenant is not enabled for this report type."

[!NOTE] CSV column headers use PascalCase (for example, `BilledStandardRequestCount`), and JSON properties use camelCase (for example, `billedStandardRequestCount`) to maintain consistency with other Microsoft Graph reporting APIs.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Reports.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /reports/getSharePointApiUsage(period='{period_value}')
GET /reports/getSharePointApiUsage(date={date_value})
GET /reports/getSharePointApiUsage(period='{period_value}',appId='{appId_value}')
GET /reports/getSharePointApiUsage(date={date_value},appId='{appId_value}')
GET /reports/getSharePointApiUsage(period='{period_value}',reportType='{reportType_value}')
GET /reports/getSharePointApiUsage(date={date_value},reportType='{reportType_value}')
GET /reports/getSharePointApiUsage(period='{period_value}',appId='{appId_value}',reportType='{reportType_value}')
GET /reports/getSharePointApiUsage(date={date_value},appId='{appId_value}',reportType='{reportType_value}')
GET /reports/getSharePointApiUsage(period='{period_value}')?$format={format}
```

## Function parameters

In the request URL, provide the following parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| appId | String | Optional. A comma-separated list of application GUIDs to filter results. When specified, only detail rows for the specified applications are returned and the summary row is excluded. |
| date | Date | Required if **period** isn't specified. Specifies the date for the report. Accepts `YYYY-MM-DD` format (for example, `2026-02-05`). Can't be used with **period**. Can't be a future date. |
| period | String | Required if **date** isn't specified. Specifies the length of time over which the report is aggregated. The supported values are: `D1`, `D7`, `D30`. Can't be used with **date**. |
| reportType | String | Optional. The type of usage report to return. The possible values are: `egressReport`, `throttlingReport`, `sharePointServicePrioritizationReport`. Default is `egressReport`. The report type determines which columns appear in the response. |

## Optional query parameters

This method supports the `$format`, `$skip`, and `$top`[OData query parameters](/en-us/graph/query-parameters) to customize the response.

| Parameter | Type | Description |
| --- | --- | --- |
| `$format` | String | The response format. Supported values: `csv`, `text/csv`, `json`, `application/json`. Default: `text/csv`. |
| `$skip` | Int32 | JSON only. The number of items to skip for pagination. Not supported with CSV format. |
| `$top` | Int32 | JSON only. The number of items to return per page. Not supported with CSV format. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and usage data in the requested format.

If no usage data is available for the specified period or date, this method returns a `204 No Content` response with an empty response body.

### CSV format

If successful with CSV format, this method returns a `200 OK` response with content type `text/csv`. The CSV data is returned directly in the response body.

> 
> **Note:** Unlike most other Microsoft Graph reports APIs that return a `302 Found` redirect to a preauthenticated download URL, this API returns the CSV data directly in the response body with a `200 OK` response.

The CSV file column headers depend on the `reportType` parameter:

- `egressReport` (default):

    `UsageDateTime,ServiceArea,TenantId,appId,UsageMB,UsageRequests,ActiveApps`
- `throttlingReport`:

    `UsageDateTime,ServiceArea,TenantId,AppId,UsageRequests,ThrottledRequests,ActiveApps`
- `sharePointServicePrioritizationReport`:

    `UsageDateTime,ServiceArea,TenantId,AppId,UsageRequests,StandardRequestCount,HeavyRequestCount,BilledStandardRequestCount,BilledHeavyRequestCount,ActiveApps`

The first data row is a summary row with ActiveApps populated and AppId empty. Subsequent rows are per-app, per-date details with AppId populated and ActiveApps empty. Data points are ordered by UsageDateTime descending (most recent first).

### JSON format

If successful with JSON format, this method returns a structured object with `summary` and `details` properties. The `summary` contains aggregated totals, and `details` contains an array of per-application, per-date details. The `summary` is `null` when an `appId` filter is specified. The `details` array supports pagination via `$skip` and `$top` query parameters. The report type determines which properties each data point includes. For more information, see [sharePointApiUsageDataPoint](resources/sharepointapiusagedatapoint).

## Examples

### Example 1: Get usage for last 7 days (CSV format, default)

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7')?$format=text/csv
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: text/csv

UsageDateTime,ServiceArea,TenantId,AppId,UsageMB,UsageRequests,ActiveApps
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,,128000,15000,5
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,00000003-0000-0ff1-ce00-000000000000,82000,8500,
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,ab9b8c07-8f02-4f72-87fa-80105867a763,46000,4500,
2026-02-03T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,00000003-0000-0ff1-ce00-000000000000,75000,7000,
2026-02-03T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,ab9b8c07-8f02-4f72-87fa-80105867a763,38000,3500,
```

### Example 2: Get usage for a specific date (JSON format)

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(date=2026-02-04)?$format=application/json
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
  "summary": {
    "usageDateTime": "2026-02-04T00:00:00Z",
    "serviceArea": "OneDrive and SharePoint",
    "tenantId": "12345678-1234-1234-1234-123456789abc",
    "appId": null,
    "usageMB": 128000,
    "usageRequests": 15000,
    "activeApps": 5
  },
  "details": [
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageMB": 82000,
      "usageRequests": 8500,
      "activeApps": null
    },
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "ab9b8c07-8f02-4f72-87fa-80105867a763",
      "usageMB": 46000,
      "usageRequests": 4500,
      "activeApps": null
    }
  ]
}
```

### Example 3: Filter by application ID

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',appId='75b613ff-af8b-48bb-b872-e06048ccf8ea')?$format=text/csv
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: text/csv

UsageDateTime,ServiceArea,TenantId,AppId,UsageMB,UsageRequests,ActiveApps
2025-08-28T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,75b613ff-af8b-48bb-b872-e06048ccf8ea,2432,1500,
```

### Example 4: Get JSON response

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7')?$format=application/json
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "summary": {
    "usageDateTime": "2026-02-04T00:00:00Z",
    "serviceArea": "OneDrive and SharePoint",
    "tenantId": "12345678-1234-1234-1234-123456789abc",
    "appId": null,
    "usageMB": 128000,
    "usageRequests": 15000,
    "activeApps": 5
  },
  "details": [
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageMB": 82000,
      "usageRequests": 8500,
      "activeApps": null
    },
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "ab9b8c07-8f02-4f72-87fa-80105867a763",
      "usageMB": 46000,
      "usageRequests": 4500,
      "activeApps": null
    }
  ]
}
```

> 
> **Note:** JSON format returns a structured object with `summary` containing aggregated totals and `details` containing per-application details. The `details` array supports pagination via `$skip` and `$top` query parameters.

### Example 5: Get JSON response with appId filter

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',appId='00000003-0000-0ff1-ce00-000000000000')?$format=application/json
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "summary": null,
  "details": [
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageMB": 82000,
      "usageRequests": 8500,
      "activeApps": null
    },
    {
      "usageDateTime": "2026-02-03T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageMB": 75000,
      "usageRequests": 7000,
      "activeApps": null
    }
  ]
}
```

> 
> **Note:** When an `appId` filter is specified, the `summary` property is `null` and only filtered detail rows appear in the `details` array.

### Example 6: Get throttling report (CSV format)

#### Request

The following example shows a request that returns the throttling report. The response includes the `throttledRequests` column instead of `usageMB`.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',reportType='throttlingReport')?$format=text/csv
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: text/csv

UsageDateTime,ServiceArea,TenantId,AppId,UsageRequests,ThrottledRequests,ActiveApps
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,,15000,320,5
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,00000003-0000-0ff1-ce00-000000000000,8500,210,
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,ab9b8c07-8f02-4f72-87fa-80105867a763,4500,90,
```

### Example 7: Get throttling report (JSON format)

#### Request

The following example shows a request that returns the throttling report in JSON format. Each data point includes the `throttledRequests` property instead of `usageMB`.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',reportType='throttlingReport')?$format=application/json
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
  "summary": {
    "usageDateTime": "2026-02-04T00:00:00Z",
    "serviceArea": "OneDrive and SharePoint",
    "tenantId": "12345678-1234-1234-1234-123456789abc",
    "appId": null,
    "usageRequests": 15000,
    "throttledRequests": 320,
    "activeApps": 5
  },
  "details": [
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageRequests": 8500,
      "throttledRequests": 210,
      "activeApps": null
    },
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "ab9b8c07-8f02-4f72-87fa-80105867a763",
      "usageRequests": 4500,
      "throttledRequests": 90,
      "activeApps": null
    }
  ]
}
```

### Example 8: Get throttling report filtered by application ID (CSV format)

#### Request

The following example shows a request that returns the throttling report for a specific application. Because an `appId` filter is specified, only detail rows are returned and the summary row is excluded.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',reportType='throttlingReport',appId='00000003-0000-0ff1-ce00-000000000000')?$format=text/csv
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: text/csv

UsageDateTime,ServiceArea,TenantId,AppId,UsageRequests,ThrottledRequests,ActiveApps
2026-02-04T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,00000003-0000-0ff1-ce00-000000000000,8500,210,
2026-02-03T00:00:00Z,OneDrive and SharePoint,12345678-1234-1234-1234-123456789abc,00000003-0000-0ff1-ce00-000000000000,7000,180,
```

### Example 9: Get a SharePoint service prioritization report in JSON format

The following example shows a request that returns SharePoint service prioritization request and billing metrics.

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',reportType='sharePointServicePrioritizationReport')?$format=application/json
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "summary": {
    "usageDateTime": "2026-02-04T00:00:00Z",
    "serviceArea": "OneDrive and SharePoint",
    "tenantId": "12345678-1234-1234-1234-123456789abc",
    "appId": null,
    "usageRequests": 15000,
    "standardRequestCount": 12000,
    "heavyRequestCount": 3000,
    "billedStandardRequestCount": 11500,
    "billedHeavyRequestCount": 2800,
    "activeApps": 5
  },
  "details": [
    {
      "usageDateTime": "2026-02-04T00:00:00Z",
      "serviceArea": "OneDrive and SharePoint",
      "tenantId": "12345678-1234-1234-1234-123456789abc",
      "appId": "00000003-0000-0ff1-ce00-000000000000",
      "usageRequests": 8500,
      "standardRequestCount": 7000,
      "heavyRequestCount": 1500,
      "billedStandardRequestCount": 6800,
      "billedHeavyRequestCount": 1400,
      "activeApps": null
    }
  ]
}
```

### Example 10: No data available

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(date=2026-02-01)
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 11: Error - Missing both parameters

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage
```

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
Content-Type: application/json

{
  "error": {
    "code": "invalidRequest",
    "message": "Either 'period' OR 'date' parameter must be provided."
  }
}
```

### Example 12: Error - Both parameters provided

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',date=2026-02-01)
```

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
Content-Type: application/json

{
  "error": {
    "code": "invalidRequest",
    "message": "Cannot specify both 'period' and 'date' parameters. Provide only one."
  }
}
```

### Example 13: Error - Invalid period

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D90')
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 400 Bad Request
Content-Type: application/json

{
  "error": {
    "code": "invalidRequest",
    "message": "Invalid period 'D90'. Allowed values: D1, D7, D30."
  }
}
```

### Example 14: Error - Tenant not onboarded for preview

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7')
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 403 Forbidden
Content-Type: application/json

{
  "error": {
    "code": "accessDenied",
    "message": "Tenant {tenantId} is not enabled for this preview feature."
  }
}
```

### Example 15: Error - Report type not enabled for the tenant

#### Request

The following example shows a request for a report type that the tenant hasn't enabled (onboarded).

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/reports/getSharePointApiUsage(period='D7',reportType='throttlingReport')
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 403 Forbidden
Content-Type: application/json

{
  "error": {
    "code": "accessDenied",
    "message": "Tenant is not enabled for this report type.",
    "innerError": {
      "date": "2026-06-25T22:53:30",
      "request-id": "2b4784fc-4d55-4d4c-94f8-09edab9db300",
      "client-request-id": "526cdd74-ba54-2e21-debe-72a65718a7b9"
    }
  }
}
```