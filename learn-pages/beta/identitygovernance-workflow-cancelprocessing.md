---
ms.date: 2026-03-26T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# workflow: cancelProcessing - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.identityGovernance

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Cancel one or more [workflow](resources/identitygovernance-workflow) runs that are currently in `queued` or `inProgress` status. Currently limited to canceling one run per request.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | LifecycleWorkflows-Workflow.ReadWrite.All | LifecycleWorkflows.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | LifecycleWorkflows-Workflow.ReadWrite.All | LifecycleWorkflows.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Lifecycle Workflows Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /identityGovernance/lifecycleWorkflows/workflows/{workflow-id}/cancelProcessing
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table shows the parameters that are required with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| scope | [microsoft.graph.identityGovernance.cancelScope](resources/identitygovernance-cancelscope) | Defines the scope of workflow runs to cancel. Currently only [cancelRunsScope](resources/identitygovernance-cancelrunsscope) is supported. Required. |

### cancelRunsScope properties

When using [cancelRunsScope](resources/identitygovernance-cancelrunsscope), the `@odata.type` property is required in the request body.

| Property | Type | Description |
| --- | --- | --- |
| @odata.type | String | Must be `#microsoft.graph.identityGovernance.cancelRunsScope`. Required. |
| runs | [microsoft.graph.identityGovernance.run](resources/identitygovernance-run) collection | The workflow runs to cancel. Currently limited to one run per request. Required. |

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Example 1: Successfully cancel a workflow run

The following example shows a request that successfully cancels a single workflow run.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/workflows/14879e66-9ea9-48d0-804d-8fea672d0341/cancelProcessing
Content-Type: application/json

{
  "scope": {
    "@odata.type": "#microsoft.graph.identityGovernance.cancelRunsScope",
    "runs": [
      {
        "id": "8cdf25a8-c9d2-423e-a03d-3f39f03c3e97"
      }
    ]
  }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identitygovernance-workflow-cancelprocessing?view=graph-rest-1.0&accept=text/markdown)
