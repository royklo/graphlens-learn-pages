---
ms.date: 2025-09-04T00:00:00.0000000Z
updated_at: 2026-02-06T20:02:00.0000000Z
git_commit_id: 3e46064b965650a60a7ee664b258c55234d5f1f9
---

# List reprocessedRuns for a run - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.identityGovernance

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the reprocessed [run](resources/identitygovernance-run) objects and their properties for a lifecycle workflow.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Global Reader* and *Lifecycle Workflows Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
GET /identityGovernance/lifecycleWorkflows/deletedItems/workflows/{workflowId}/executionScope/{userProcessingResultId}/reprocessedRuns/{runId}/reprocessedRuns
```

## Optional query parameters

Not supported.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [run](resources/identitygovernance-run) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/deletedItems/workflows/78799042-265a-4e8f-8d61-94a2dcd2d395/executionScope/dad77a47-6eda-4de7-bc37-fe8eb5aaf17d/reprocessedRuns/59e537bd-f960-4bc3-83ad-3de051f4d7f9/reprocessedRuns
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
  "@odata.context": "https://canary.graph.microsoft.com/testprodbetalcwlocalschedel/$metadata#identityGovernance/lifecycleWorkflows/workflows('78799042-265a-4e8f-8d61-94a2dcd2d395')/runs",
  "value": [
    {
   "id": "78799042-265a-4e8f-8d61-94a2dcd2d395_638927021459357126",
   "completedDateTime": "2025-09-05T20:50:16.3660921Z",
   "failedTasksCount": 1,
   "failedUsersCount": 0,
   "lastUpdatedDateTime": "2025-09-05T20:54:48.2113264Z",
   "processingStatus": "completedWithErrors",
   "scheduledDateTime": "2025-09-05T20:49:05.9357126Z",
   "startedDateTime": "2025-09-05T20:49:38.1264771Z",
   "successfulUsersCount": 0,
   "totalTasksCount": 1,
   "totalUsersCount": 1,
   "totalUnprocessedTasksCount": 0,
   "workflowExecutionType": "onDemand",
   "activatedOnScope": null,
   "reprocessedRuns": [
    {
     "id": "78799042-265a-4e8f-8d61-94a2dcd2d395_638927099502974630",
     "completedDateTime": null,
     "failedTasksCount": 0,
     "failedUsersCount": 0,
     "lastUpdatedDateTime": "2025-09-05T22:59:10.341998Z",
     "processingStatus": "queued",
     "scheduledDateTime": "2025-09-05T22:59:10.297463Z",
     "startedDateTime": null,
     "successfulUsersCount": 0,
     "totalTasksCount": 0,
     "totalUsersCount": 0,
     "totalUnprocessedTasksCount": 0,
     "workflowExecutionType": "activatedWithScope",
     "activatedOnScope": null
    }
   ]
  }
 ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identitygovernance-run-list-reprocessedruns?view=graph-rest-1.0&accept=text/markdown)
