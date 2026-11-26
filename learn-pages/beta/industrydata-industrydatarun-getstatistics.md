---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# industryDataRun: getStatistics - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get statistics for an [industryDataRun](resources/industrydata-industrydatarun).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-Run.Read.All | IndustryData-Run.Start |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-Run.Read.All | IndustryData-Run.Start |

## HTTP request

```http
GET /external/industryData/runs/{industryDataRunId}/getStatistics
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

If successful, this function returns a `200 OK` response code and a [microsoft.graph.industryData.industryDataRunStatistics](resources/industrydata-industrydatarunstatistics) in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/external/industryData/runs/918d4a8f-599b-4f6a-b409-e892855db534/getStatistics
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
  "@odata.type": "#microsoft.graph.industryData.industryDataRunStatistics",
  "activityStatistics": [
    {
      "count": 154390,
      "role": "student"
    },
    {
      "count": 59820,
      "role": "teacher"
    }
  ],
  "inboundTotals": {
    "errors": 0,
    "groups": 565987,
    "matchedPeopleByRole": [
      {
        "count": 154390,
        "role": "student"
      },
      {
        "count": 59820,
        "role": "teacher"
      }
    ],
    "memberships": 1235120,
    "organizations": 16,
    "people": 278473,
    "unmatchedPeopleByRole": [],
    "warnings": 0
  },
  "runId": "918d4a8f-599b-4f6a-b409-e892855db534",
  "status": "completed"
}
```