---
ms.date: 2026-10-05T00:00:00.0000000Z
updated_at: 2026-10-16T00:45:00.0000000Z
git_commit_id: 6557055722ab8daa63762a515cbac06071478861
---

# sharePointReportSettings: disableApiUsageReport - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Disable a [SharePoint API usage report metric](resources/apiusagereportenablementstatus) for the tenant. After you disable a metric, SharePoint stops collecting and reporting data for that specific usage metric.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ReportSettings.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /admin/reportSettings/sharePoint/disableApiUsageReport
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| metric | String | The name of the API usage report metric to disable. The supported values are: `egressReport`, `sharePointServicePrioritizationReport`, `throttlingReport`. Required. |

## Response

If successful, this action returns a `200 OK` response code and an [apiUsageReportEnablementStatus](resources/apiusagereportenablementstatus) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/admin/reportSettings/sharePoint/disableApiUsageReport
Content-Type: application/json

{
  "metric": "egressReport"
}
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
  "@odata.type": "#microsoft.graph.apiUsageReportEnablementStatus",
  "metric": "egressReport",
  "onboardingStatus": "disabling"
}
```