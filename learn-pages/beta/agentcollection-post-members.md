---
ms.date: 2025-11-14T00:00:00.0000000Z
updated_at: 2026-04-28T10:37:00.0000000Z
git_commit_id: 4dc274c618ba19ac70bd335aa314b315221fe83e
---

# Add agentInstance to agentCollection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Important

**Upcoming change to Agent Registry APIs**

Starting May 2026, the Agent Registry APIs in Microsoft Graph will be replaced by the [Agent Registry APIs powered by Microsoft Agent 365](/en-us/microsoft-agent-365/admin/graph-api). This change consolidates agent management experiences to make it easier to observe, govern, and secure all agents in your tenant. We recommend that you plan to migrate to the new Agent 365-based APIs when they are released. Learn more about [Agent Registry convergence with Microsoft Agent 365](/en-us/entra/agent-id/agent-registry-convergence).

Add an [agentInstance](resources/agentinstance) to an [agentCollection](resources/agentcollection).To add multiple agentInstance in batch, consider using [JSON batching](/en-us/graph/json-batching).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentCollection.ReadWrite.All and AgentInstance.Read.All | AgentCollection.ReadWrite.All and AgentInstance.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentCollection.ReadWrite.ManagedBy and AgentInstance.Read.All | AgentCollection.ReadWrite.All, AgentCollection.ReadWrite.ManagedBy and AgentInstance.Read.All, AgentCollection.ReadWrite.ManagedBy and AgentInstance.ReadWrite.All, AgentCollection.ReadWrite.ManagedBy and AgentInstance.ReadWrite.ManagedBy |

Important

In addition to the permissions listed in the preceding table, the following lesser-privileged permissions scoped to the special collections are supported for this API:

- For the **Global** collection: *AgentCollection.ReadWrite.Global* and *AgentInstance.Read.All*; *AgentCollection.ReadWrite.Global* and *AgentInstance.ReadWrite.All*
- For the **Quarantined** collection: *AgentCollection.ReadWrite.Quarantined* and *AgentInstance.Read.All*; *AgentCollection.ReadWrite.Quarantined* and *AgentInstance.ReadWrite.All*

Important

When using delegated permissions, the authenticated user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation.

*Agent Registry Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /agentRegistry/agentInstances/{agentInstanceId}/collections/{agentCollectionId}/members/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON object that contains a **@odata.id** property with a reference by ID to an [agentInstance](resources/agentinstance).

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/agentRegistry/agentInstances/{agentInstanceId}/collections/{agentCollectionId}/members/$ref
Content-Type: application/json

{
  "@odata.id": "https://graph.microsoft.com/beta/agentRegistry/agentInstances('agent-instance-id')"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```