---
ms.date: 2024-11-05T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 2564e90377b05b85333127fbaee5644caff0b2dc
---

# accessPackageAssignmentRequest: cancel - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

In [Microsoft Entra Entitlement Management](resources/entitlementmanagement-overview), cancel [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest) objects that are in a cancelable state: `accepted`, `pendingApproval`, `pendingNotBefore`, `pendingApprovalEscalated`.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementMgmt-SubjectAccess.ReadWrite | EntitlementManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Tip

The role and permission required for delegated access using work or school accounts depend on whose request is being canceled.

**End users canceling their own request:**

- The signed-in user **doesn't need** an administrator role.
- The least privileged permission is `EntitlementMgmt-SubjectAccess.ReadWrite`.

**Administrators canceling requests submitted by others:**

- The least privileged permission is `EntitlementManagement.ReadWrite.All`.
- The signed-in user **must**be assigned a supported administrator role. Supported roles, from least to most privileged:
    - A [role in the Entitlement Management system](/en-us/entra/id-governance/entitlement-management-delegate):
        - *Access package assignment manager*. **This is the least privileged option**
        - *Access package manager*
        - *Catalog owner*
    - A more privileged [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json):
        - *Identity Governance Administrator*

In app-only scenarios, the calling app can be assigned one of the preceding supported roles instead of the `EntitlementManagement.ReadWrite.All` application permission. The *Access package assignment manager* role is less privileged than the `EntitlementManagement.ReadWrite.All` application permission.

For more information, see [Delegation and roles in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate) and [how to delegate access governance to access package managers in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate-managers).

## HTTP request

Note

The `/accessPackageAssignmentRequests` path will be retired soon. Use the `/assignmentRequests` path instead.

```http
POST /identityGovernance/entitlementManagement/assignmentRequests/{accessPackageAssignmentRequestId}/cancel
POST /identityGovernance/entitlementManagement/accessPackageAssignmentRequests/{id}/cancel
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of an [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest) object.

For a non-administrator user to cancel their own request, the request must contain the **id** of the [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest) and a **requestStatus** with a value of `cancelled`.

## Response

If successful, this method returns a `200 OK` response code. It doesn't return anything in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackageAssignmentRequests/{id}/cancel

{
  "id":"request-id",
  "requestStatus":"cancelled"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/accesspackageassignmentrequest-cancel?view=graph-rest-1.0&accept=text/markdown)
