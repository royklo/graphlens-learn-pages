---
ms.date: 2024-07-30T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Assign appliesTo - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Assign an [appManagementPolicy](resources/appmanagementpolicy) policy object to an application or service principal object. The application or service principal adopts this policy over the tenant-wide [tenantAppManagementPolicy](resources/tenantappmanagementpolicy) setting. Only one policy object can be assigned to an application or service principal.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application.Read.All and Policy.ReadWrite.ApplicationConfiguration | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Application.Read.All and Policy.ReadWrite.ApplicationConfiguration | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Cloud Application Administrator
- Application Administrator

## HTTP request

```http
POST /applications/{id}/appManagementPolicies/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, provide a reference to a single policy object from the [appManagementPolicies](resources/appmanagementpolicy) collection.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Assign an appManagementPolicy to an application object

#### Request

The following example shows a request to assign an appManagementPolicy to an application.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/applications/{id}/appManagementPolicies/$ref
Content-type: application/json

{
 "@odata.id":"https://graph.microsoft.com/v1.0/policies/appManagementPolicies/{id}"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Assign an appManagementPolicy to a service principal object

#### Request

The following example shows a request to assign an appManagementPolicy to a service principal.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/servicePrincipals/{id}/appManagementPolicies/$ref

{
 "@odata.id":"https://graph.microsoft.com/v1.0/policies/appManagementPolicies/{id}"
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

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/appmanagementpolicy-post-appliesto?view=graph-rest-beta&accept=text/markdown)
