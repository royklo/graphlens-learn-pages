---
ms.date: 2024-08-14T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List reflectCheckInResponses - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [Reflect check-ins](resources/reflectcheckinresponse) that were submitted by a student.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EduReports-Reflect.ReadAnonymous.All | EduReports-Reflect.Read.All |

## HTTP request

```http
GET /education/reports/reflectCheckInResponses
```

## Optional query parameters

This method supports the `$top`, `$filter`, `$count`, `$skiptoken` and `$select` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [reflectCheckInResponse](resources/reflectcheckinresponse) objects in the response body.

## Examples

### Example 1: Get a list of the Reflect check-in responses from the last 24 hours

The following example shows how to get a list of the Reflect check-in responses from the last 24 hours.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/education/reports/reflectCheckInResponses
```

---

#### Response

The following example shows the default response that includes Reflect check-in responses from the last 24 hours.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#education/reports/reflectCheckInResponses",
  "value": [
    {
      "creatorId": "0f1503b6-15fb-ea4a-ba6e-21b31e8a9b5c",
      "classId": "f2df94da-9a47-4c65-958c-8289ae30243b",
      "checkInId": "b8fc7306-068e-4380-93d4-ee72019a50fe",
      "checkInTitle": "How are you feeling today?",
      "isClosed": false,
      "createdDateTime": "2023-09-19T11:44:16.0821219Z",
      "responderId": "f2df94da-9a47-4c65-958c-8289ae30243b",
      "responseFeedback": "pleasant",
      "responseEmotion": "motivated",
      "submitDateTime": "2023-09-19T11:46:16.2813907Z"
    },
    {
      "creatorId": "0f1503b6-15fb-ea4a-ba6e-21b31e8a9b5c",
      "classId": null,
      "checkInId": "b8fc7306-068e-4380-93d4-ee72019a50fe",
      "checkInTitle": "How are you feeling today?",
      "isClosed": false,
      "createdDateTime": "2023-09-19T11:44:16.0821219Z",
      "responderId": "958c7306-9a47-15fb-958c-8289ae30243b",
      "responseFeedback": "unpleasant",
      "responseEmotion": "bored",
      "submitDateTime": "2023-09-19T11:55:16.2813907Z"
    }
  ]
}
```

### Example 2: Get a list of the Reflect check-in responses for a specific date using $filter

The following example shows how to get a list of the Reflect check-in responses for a specific date using the `$filter` query parameter. The requested time range must be 24 hours or shorter.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/education/reports/reflectCheckInResponses?$filter=submitDateTime gt 2023-10-10T00:00:00.000Z and submitDateTime lt 2023-10-11T00:00:00.000Z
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#education/reports/reflectCheckInResponses",
  "value": [
    {
      "creatorId": "0f1503b6-15fb-ea4a-ba6e-21b31e8a9b5c",
      "classId": "f2df94da-9a47-4c65-958c-8289ae30243b",
      "checkInId": "b8fc7306-068e-4380-93d4-ee72019a50fe",
      "checkInTitle": "How are you feeling today?",
      "isClosed": false,
      "createdDateTime": "2023-10-10T11:44:16.0821219Z",
      "responderId": "f2df94da-9a47-4c65-958c-8289ae30243b",
      "responseFeedback": "pleasant",
      "responseEmotion": "motivated",
      "submitDateTime": "2023-10-10T11:46:16.2813907Z"
    },
    {
      "creatorId": "0f1503b6-15fb-ea4a-ba6e-21b31e8a9b5c",
      "classId": null,
      "checkInId": "b8fc7306-068e-4380-93d4-ee72019a50fe",
      "checkInTitle": "How are you feeling today?",
      "isClosed": false,
      "createdDateTime": "2023-10-10T11:44:16.0821219Z",
      "responderId": "958c7306-9a47-15fb-958c-8289ae30243b",
      "responseFeedback": "unpleasant",
      "responseEmotion": "bored",
      "submitDateTime": "2023-10-10T11:55:16.2813907Z"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/reportsroot-list-reflectcheckinresponses?view=graph-rest-1.0&accept=text/markdown)
