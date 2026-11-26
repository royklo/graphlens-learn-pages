---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# resourcePolicyAssignment: restore - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Restore a deleted [resourcePolicyAssignment](resources/resourcepolicyassignment) object during its 30-day retention period.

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
POST /admin/resourcePolicy/deletedItems/assignments/{resourcePolicyAssignment-uniqueName}/restore
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body.

## Response

If successful, this method returns `200 OK` and a [resourcePolicyAssignment](resources/resourcepolicyassignment) object in the response body.

## Examples

### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/deletedItems/assignments/tenant_application_baseline/restore
```

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.resourcePolicyAssignment",
  "@odata.etag": "\"c84ce7ba-aa4b-4f10-8f3a-7c65814597c3\"",
  "uniqueName": "tenant_application_baseline",
  "isEnabled": true,
  "scope": "/",
  "enforcementMode": "doNotEnforce",
  "createdDateTime": "2026-10-22T12:05:00Z",
  "lastModifiedDateTime": "2026-10-22T12:05:00Z",
  "deletedDateTime": null,
  "assignedPolicy": {
    "@odata.type": "#microsoft.graph.policyDefinitionReference",
    "policyUniqueName": "require_application_name",
    "version": "1.0.0"
  },
  "params": {}
}
```