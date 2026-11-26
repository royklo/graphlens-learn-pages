---
ms.date: 2026-05-15T00:00:00.0000000Z
updated_at: 2026-08-05T00:35:00.0000000Z
git_commit_id: d15437cb48af3d54ef6ba33a52c2cc38bc29e22d
---

# List historyItems - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [history](resources/plannerhistoryitem) of changes made to tasks within a [plan](resources/plannerplan).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Tasks.Read | Tasks.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Tasks.Read.All | Tasks.ReadWrite.All |

## HTTP request

```http
GET /planner/plans/{plan-id}/historyItems
```

## Optional query parameters

This method supports the `$filter` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

Use `$filter` on the **occurredDateTime** property to retrieve history items within a specific time range.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [plannerHistoryItem](resources/plannerhistoryitem) objects in the response body.

## Examples

### Request

The following example shows how to get task [history items](resources/plannerhistoryitem) for a plan with a date filter.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/planner/plans/nETqF5FS2LkCp935s-FIFm2QAFkHM/historyItems?$filter=occurredDateTime gt 2025-11-01T00:00:00Z and occurredDateTime lt 2025-12-01T00:00:00Z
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#planner/plans('nETqF5FS2LkCp935s-FIFm2QAFkHM')/historyItems",
  "value": [
    {
      "@odata.type": "#microsoft.graph.taskHistoryItem",
      "id": "historyItem-id-1",
      "planId": "nETqF5FS2LkCp935s-FIFm2QAFkHM",
      "entityId": "dYsWHy7-WEGMQsMaPBv_9ZUAOzQz",
      "entityType": "task",
      "eventType": "created",
      "occurredDateTime": "2026-01-12T14:16:26.5896957Z",
      "actor": {
        "user": {
          "displayName": null,
          "id": "6699294c-9300-4ad8-a768-af3407b5e0fe"
        },
        "application": {
          "displayName": null,
          "id": "09abbdfd-ed23-44ee-a2d9-a627a41c90f3"
        }
      },
      "oldData": null,
      "newData": {
        "createdBy": {
          "user": {
            "displayName": null,
            "id": "6699294c-9300-4ad8-a768-af3407b5e0fe"
          },
          "application": {
            "displayName": null,
            "id": "09abbdfd-ed23-44ee-a2d9-a627a41c90f3"
          }
        },
        "bucketId": "0LHuWF3PrUqKYzq-TcR3oJUADFn8",
        "isArchived": false,
        "title": "Initial Task Title",
        "orderHint": "8584333795589189673P,",
        "percentComplete": 0,
        "priority": 5
      }
    },
    {
      "@odata.type": "#microsoft.graph.taskHistoryItem",
      "id": "historyItem-id-2",
      "planId": "nETqF5FS2LkCp935s-FIFm2QAFkHM",
      "entityId": "dYsWHy7-WEGMQsMaPBv_9ZUAOzQz",
      "entityType": "task",
      "eventType": "updated",
      "occurredDateTime": "2026-01-12T15:16:26.5896957Z",
      "actor": {
        "user": {
          "displayName": null,
          "id": "6699294c-9300-4ad8-a768-af3407b5e0fe"
        },
        "application": {
          "displayName": null,
          "id": "09abbdfd-ed23-44ee-a2d9-a627a41c90f3"
        }
      },
      "oldData": {
        "title": "Initial Task Title",
        "percentComplete": 0
      },
      "newData": {
        "title": "Updated Task Title",
        "percentComplete": 50
      }
    }
  ]
}
```