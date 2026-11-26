---
ms.date: 2025-10-07T00:00:00.0000000Z
updated_at: 2026-03-23T13:01:00.0000000Z
git_commit_id: 0340b4f161c820ea2a3300a1917d44e31206ed77
---

# Delete policyDeletableItem - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Permanently delete a [policyDeletableItem](resources/policydeletableitem) object, which might be one of the following deleted policy types:

- [crossTenantAccessPolicyConfigurationPartner](resources/crosstenantaccesspolicyconfigurationpartner)
- [crossTenantIdentitySyncPolicyPartner](resources/crosstenantidentitysyncpolicypartner)
- [conditionalAccessPolicy](resources/conditionalaccesspolicy)
- [namedLocation](resources/namedlocation)

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

### Permissions for restoring cross-tenant access policy objects

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts where the signed-in user is acting on another user, they must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Teams Administrator - excluding identity synchronization settings
- Security Administrator

### Permissions for restoring conditional access policy objects

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.CrossTenantAccess | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.CrossTenantAccess | Not available. |

Important

For delegated access using work or school accounts where the signed-in user is acting on another user, they must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Security Administrator
- Conditional Access Administrator

## HTTP request

Permanently delete a **crossTenantAccessPolicyConfigurationPartner** object:

```http
DELETE /policies/deletedItems/crossTenantPartners/{id}
```

Permanently delete a **crossTenantIdentitySyncPolicyPartner** object:

```http
DELETE /policies/deletedItems/crossTenantSyncPolicyPartners/{id}
```

Permanently delete a **conditionalAccessPolicy** object:

```http
DELETE /identity/conditionalAccess/deletedItems/policies/{id}
```

Permanently delete a **namedLocation** object:

```http
DELETE /identity/conditionalAccess/deletedItems/namedLocations/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Permanently delete a deleted crossTenantAccessPolicyConfigurationPartner object

#### Request

The following example shows a request for crossTenantAccessPolicyConfigurationPartner.

# [HTTP](#tab/http)
```HTTP
DELETE https://graph.microsoft.com/beta/policies/deletedItems/crossTenantPartners/809cbbd2-2325-4c17-bd51-f8f098db19c8
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Permanently delete a deleted crossTenantIdentitySyncPolicyPartner object

#### Request

The following example shows a request for crossTenantIdentitySyncPolicyPartner.

# [HTTP](#tab/http)
```HTTP
DELETE https://graph.microsoft.com/beta/policies/deletedItems/crossTenantSyncPolicyPartners/809cbbd2-2325-4c17-bd51-f8f098db19c8
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 3: Permanently delete a deleted conditionalAccessPolicy object

#### Request

The following example shows a request for conditionalAccessPolicy.

# [HTTP](#tab/http)
```HTTP
DELETE https://graph.microsoft.com/beta/identity/conditionalAccess/deletedItems/policies/4fa582af-f900-495c-9772-ccf34d5a95fc
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 4: Permanently delete a deleted namedLocation object

#### Request

The following example shows a request for namedLocation.

# [HTTP](#tab/http)
```HTTP
DELETE https://graph.microsoft.com/beta/identity/conditionalAccess/deletedItems/namedLocations/b5b69bc9-3e36-4fa0-bc7f-f0e5fd3aebf1
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```