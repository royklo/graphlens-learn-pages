---
ms.date: 2025-11-06T00:00:00.0000000Z
updated_at: 2026-04-28T10:37:00.0000000Z
git_commit_id: 4dc274c618ba19ac70bd335aa314b315221fe83e
---

# Update agentCollection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Important

**Upcoming change to Agent Registry APIs**

Starting May 2026, the Agent Registry APIs in Microsoft Graph will be replaced by the [Agent Registry APIs powered by Microsoft Agent 365](/en-us/microsoft-agent-365/admin/graph-api). This change consolidates agent management experiences to make it easier to observe, govern, and secure all agents in your tenant. We recommend that you plan to migrate to the new Agent 365-based APIs when they are released. Learn more about [Agent Registry convergence with Microsoft Agent 365](/en-us/entra/agent-id/agent-registry-convergence).

Update the properties of an [agentCollection](resources/agentcollection) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentCollection.ReadWrite.All | AgentCollection.ReadWrite.Global, AgentCollection.ReadWrite.Quarantined |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentCollection.ReadWrite.All | AgentCollection.ReadWrite.ManagedBy |

Important

In addition to the permissions listed in the preceding table, the following lesser-privileged delegated permissions scoped to the special collections are supported for this API:

- *AgentCollection.ReadWrite.Global* for **Global** collection
- *AgentCollection.ReadWrite.Quarantined* for **Quarantined** collection

Important

When using delegated permissions, the authenticated user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation.

*Agent Registry Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /agentRegistry/agentCollections/{agentCollectionId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| ownerIds | String collection | List of owner identifiers for the agent collection, can be users or service principals. Required. |
| managedBy | String | Application (service principal) id managing the collection. Optional. |
| originatingStore | String | Source system/store where the collection originated. Optional. |
| createdBy | String | User who created the collection. Optional. |
| displayName | String | Friendly name of the collection. Required. |
| description | String | Description / purpose of the collection. Optional. |
| createdDateTime | DateTimeOffset | Timestamp when created. Optional. |
| lastModifiedDateTime | DateTimeOffset | Timestamp of last update. Optional. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/agentRegistry/agentCollections/{agentCollectionId}
Content-Type: application/json

{
  "displayName": "New Display Name"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```