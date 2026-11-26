---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-07-04T00:35:00.0000000Z
git_commit_id: 731368bc8cb890b0514a673840a5e08ece2ce4c5
---

# List runs - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.identityGovernance

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [run](resources/identitygovernance-run) objects and their properties for a [workflow](resources/identitygovernance-workflow).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | LifecycleWorkflows-Reports.Read.All | LifecycleWorkflows.Read.All, LifecycleWorkflows.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | LifecycleWorkflows-Reports.Read.All | LifecycleWorkflows.Read.All, LifecycleWorkflows.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Global Reader* and *Lifecycle Workflows Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
GET /identityGovernance/lifecycleWorkflows/workflows/{workflowId}/runs/
```

## Optional query parameters

This method supports the `$select`, `$orderby`, and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.identityGovernance.run](resources/identitygovernance-run) objects in the response body.

## Examples

### Example 1: List the run reports for a workflow

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/workflows/14879e66-9ea9-48d0-804d-8fea672d0341/runs/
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/lifecycleWorkflows/workflows('14879e66-9ea9-48d0-804d-8fea672d0341')/runs",
    "@odata.count": 2,
    "value": [
        {
            "id": "dad77a47-6eda-4de7-bc37-fe8eb5aaf17d",
            "completedDateTime": "2022-08-24T23:28:11.1348863Z",
            "failedTasksCount": 0,
            "failedUsersCount": 0,
            "lastUpdatedDateTime": "2022-08-24T23:33:09.186588Z",
            "processingStatus": "completed",
            "scheduledDateTime": "2022-08-24T23:28:01.6476554Z",
            "startedDateTime": "2022-08-24T23:28:04.5688752Z",
            "successfulUsersCount": 2,
            "totalTasksCount": 4,
            "totalUsersCount": 2,
            "totalUnprocessedTasksCount": 0,
            "workflowExecutionType": "onDemand"
        },
        {
            "id": "a512bb50-3423-4bdc-ad5e-9731095b3b9a",
            "completedDateTime": "2022-08-25T00:15:11.8535443Z",
            "failedTasksCount": 0,
            "failedUsersCount": 0,
            "lastUpdatedDateTime": "2022-08-25T00:20:05.8667912Z",
            "processingStatus": "completed",
            "scheduledDateTime": "2022-08-25T00:15:04.0253846Z",
            "startedDateTime": "2022-08-25T00:15:05.1818741Z",
            "successfulUsersCount": 2,
            "totalTasksCount": 4,
            "totalUsersCount": 2,
            "totalUnprocessedTasksCount": 0,
            "workflowExecutionType": "onDemand"
        }
    ]
}
```

### Example 2: List the run reports for a workflow and select specific properties

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/workflows/15239232-66ed-445b-8292-2f5bbb2eb833/runs?$select=id,failedTasksCount,failedUsersCount,processingStatus,totalTasksCount,totalUnprocessedTasksCount,totalUsersCount,id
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/lifecycleWorkflows/workflows('15239232-66ed-445b-8292-2f5bbb2eb833')/runs(id,failedTasksCount,failedUsersCount,processingStatus,totalTasksCount,totalUnprocessedTasksCount,totalUsersCount)",
    "value": [
        {
            "id": "e65e08a0-d68d-41dc-915b-8c4019af5cc2",
            "failedTasksCount": 0,
            "failedUsersCount": 0,
            "processingStatus": "completed",
            "totalTasksCount": 3,
            "totalUsersCount": 1,
            "totalUnprocessedTasksCount": 0
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identitygovernance-workflow-list-runs?view=graph-rest-1.0&accept=text/markdown)
