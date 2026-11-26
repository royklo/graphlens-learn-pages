---
ms.date: 2026-07-21T00:00:00.0000000Z
updated_at: 2026-09-02T00:40:00.0000000Z
git_commit_id: 5a7088511abae654b5251c4f6c1e84bc57c43ba0
---

# List goals - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the [plannerGoal](resources/plannergoal) objects associated with a [plannerPlan](resources/plannerplan) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Tasks.Read | Tasks.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Tasks.Read.All | Tasks.ReadWrite.All |

## HTTP request

```http
GET /planner/plans/{plan-id}/goals
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [plannerGoal](resources/plannergoal) objects in the response body.

This method can return any of the [HTTP status codes](/en-us/graph/errors). The most common errors that apps should handle for this method are the 403 and 404 responses. For more information about these errors, see [Common Planner error conditions](resources/planner-overview#common-planner-error-conditions).

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/planner/plans/V5pBRwb_vEugGKGpZuLnX5UAG9iy/goals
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.plannerGoal)",
  "value": [
    {
      "@odata.etag": "W/\"JzEtVGFzayAgQEBAQEBAQEBAQEBAQEBATCc=\"",
      "id": "eDsaMcSvzUqAeS1NkgTFY5UAHYBs",
      "planId": "V5pBRwb_vEugGKGpZuLnX5UAG9iy",
      "displayName": "Complete Project X",
      "priority": 1,
      "startDate": null,
      "finishDate": null,
      "notes": {
        "contentType": "html",
        "content": "This goal covers all tasks related to Project X."
      },
      "status": "onTrack"
    },
    {
      "@odata.etag": "W/\"JzEtVGFzayAgQEBAQEBAQEBAQEBAQEBBTCc=\"",
      "id": "kSjJdsWtY0eLmNpQrStUvY5UAG7cd",
      "planId": "V5pBRwb_vEugGKGpZuLnX5UAG9iy",
      "displayName": "Launch marketing campaign",
      "priority": 3,
      "startDate": null,
      "finishDate": null,
      "notes": null,
      "status": "atRisk"
    }
  ]
}
```