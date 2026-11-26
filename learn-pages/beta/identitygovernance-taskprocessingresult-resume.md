---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-07-04T00:35:00.0000000Z
git_commit_id: 731368bc8cb890b0514a673840a5e08ece2ce4c5
---

# taskProcessingResult: resume - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.identityGovernance

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Resume a [taskProcessingResult](resources/identitygovernance-taskprocessingresult) that's `inProgress`. In the default case, an Azure Logic Apps system-assigned managed identity calls this API. For more information, see [Lifecycle Workflows extensibility approach](/en-us/azure/active-directory/governance/lifecycle-workflow-extensibility).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | LifecycleWorkflows.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | LifecycleWorkflows.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Lifecycle Workflows Administrator* is the least privileged role supported for this operation.

Important

The following applies to app-only access to better follow the principle of least privilege:

- Apps specified in `authorizedApps` within the [customTaskExtensionCallbackConfiguration](resources/identitygovernance-customtaskextensioncallbackconfiguration) of the [custom task extension](resources/identitygovernance-customtaskextension) are allowed to resume the task processing result without application permissions or role assignments.
- The app specified in `resourceId` within the [azureAdTokenAuthentication](resources/identitygovernance-customtaskextensioncallbackconfiguration) of the [custom task extension](resources/identitygovernance-customtaskextension) is allowed to resume the task processing result without an application permission or role assignment.

## HTTP request

```http
POST /identityGovernance/lifecycleWorkflows/workflows/{workflowId}/tasks/{taskId}/taskProcessingResults/{taskProcessingResultsId}/resume
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a [custom extension callout response](resources/customextensioncalloutresponse).

The following table shows the parameters that can be used with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| source | String | The source of the `taskProcessingResult`. |
| type | String | The type of the `taskProcessingResult`. |
| data | [microsoft.graph.identityGovernance.customTaskExtensionCallbackData](resources/identitygovernance-customtaskextensioncallbackdata) | The customtaskextensionCallbackData of the taskProcessingResult. The logic app returns an operation status of whether or not it successfully ran. The taskprocessingresult resumes based on how the task was designed in the workflow. |

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/workflows/4f36da05-5df8-457d-adb3-b132e7b59571/tasks/e07dcdb2-0a77-4ee3-8645-3801fbe1cf9f/taskProcessingResults/6e1ec336-8d06-4386-a377-79dbab1a2eb6/resume
Content-Type: application/json
Content-length: 155

{
  "data": {
    "operationStatus": "Completed"
  },
  "source": "sample",
  "type": "lifecycleEvent"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identitygovernance-taskprocessingresult-resume?view=graph-rest-1.0&accept=text/markdown)
