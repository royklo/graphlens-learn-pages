---
ms.date: 2025-10-27T00:00:00.0000000Z
updated_at: 2026-03-24T16:02:00.0000000Z
git_commit_id: 55c203565b34a91b9db0970f4c9a7bc02e06019f
---

# Assign b2bManagementPolicy appliesTo - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Add [directoryObjects](resources/directoryobject) on which [b2bManagementPolicy](resources/b2bmanagementpolicy) object needs to be applied. The b2bManagementPolicy can only be applied to [application](resources/application) and [servicePrincipal](resources/serviceprincipal) resources.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Global Administrator* is the only role supported for this operation.

## HTTP request

```http
POST /policies/b2bManagementPolicies/{b2bManagementPolicyId}/appliesTo/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [directoryObject](resources/directoryobject) object.

## Response

If successful, this method returns a `201 Created` response code and a [directoryObject](resources/directoryobject) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/policies/b2bManagementPolicies/f596ef0d-42f9-0359-1aaa-12d02b38802a/appliesTo/$ref
Content-Type: application/json

{
  "@odata.id": " https://graph.microsoft.com/beta/directoryObjects/a6c034b8-621b-dee3-6abb-52cbce801fe9"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```