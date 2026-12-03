---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# Update resourcePolicyAssignment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update a [resourcePolicyAssignment](resources/resourcepolicyassignment) object.

Retrieve the current assignment and supply its `@odata.etag` value in the `If-Match` header. A stale ETag causes `412 Precondition Failed`; retrieve the latest assignment before retrying the update.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyAssignment.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyAssignment.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /admin/resourcePolicy/assignments/{resourcePolicyAssignment-uniqueName}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| If-Match | Required. The current assignment's ETag, returned in `@odata.etag`. |

## Request body

In the request body, supply the following properties.

| Property | Type | Description |
| --- | --- | --- |
| assignedPolicy | [assignedPolicyReference](resources/assignedpolicyreference) | A **policyDefinitionReference** with `@odata.type`, **policyUniqueName**, and **version**. |
| enforcementMode | [enforcementMode](resources/enums#enforcementmode-values) | Controls whether the effect is applied. The default is `doNotEnforce`. The possible values are: `doNotEnforce`, `enforce`, `unknownFutureValue`. |
| isEnabled | Boolean | Whether the assignment is evaluated. The default is `true`. |
| params | [Json](resources/json) | The parameter values validated against the referenced definition's **paramsSchema**. |
| scope | String | The assignment scope. Currently only `/` (tenant-wide) is supported and is the default. |

## Response

If successful, this method returns `204 No Content` with no response body.

## Examples

### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/assignments/tenant_application_baseline
Content-Type: application/json
If-Match: "c84ce7ba-aa4b-4f10-8f3a-7c65814597c1"

{
  "isEnabled": true,
  "enforcementMode": "enforce"
}
```

### Response

```http
HTTP/1.1 204 No Content
```