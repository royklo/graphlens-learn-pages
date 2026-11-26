---
ms.date: 2024-07-26T00:00:00.0000000Z
updated_at: 2026-10-08T00:36:00.0000000Z
git_commit_id: 46557f52701b004ca7cf0497f83ea838d213b9af
---

# Delete unifiedRoleDefinition - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [unifiedRoleDefinition](resources/unifiedroledefinition) object for an RBAC provider. You cannot delete built-in roles. For the directory provider, deleting an active custom role definition soft-deletes it. You can then restore the role or permanently delete it from the deleted-items collection. This feature requires a Microsoft Entra ID P1 or P2 license.

The following RBAC providers are currently supported:

- Cloud PC
- device management (Intune)
- Defender (Microsoft Defender XDR Unified RBAC)
- directory (Microsoft Entra ID)

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

The following tables show the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

### For a Cloud PC provider

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | DeviceManagementRBAC.ReadWrite.All | CloudPC.ReadWrite.All, Directory.ReadWrite.All, RoleManagement.ReadWrite.CloudPC, RoleManagement.ReadWrite.Directory |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | DeviceManagementRBAC.ReadWrite.All | CloudPC.ReadWrite.All, Directory.ReadWrite.All, RoleManagement.ReadWrite.CloudPC, RoleManagement.ReadWrite.Directory |

### For a device management (Intune) provider

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RoleManagement.ReadWrite.Directory | Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | RoleManagement.ReadWrite.Directory | Directory.ReadWrite.All |

### For a Defender provider

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RoleManagement.ReadWrite.Directory | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | RoleManagement.ReadWrite.Directory | Not available. |

### For a directory (Microsoft Entra ID) provider

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | DeviceManagementRBAC.ReadWrite.All | CloudPC.ReadWrite.All, Directory.ReadWrite.All, RoleManagement.ReadWrite.CloudPC, RoleManagement.ReadWrite.Directory |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | DeviceManagementRBAC.ReadWrite.All | CloudPC.ReadWrite.All, Directory.ReadWrite.All, RoleManagement.ReadWrite.CloudPC, RoleManagement.ReadWrite.Directory |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Privileged Role Administrator* is the least privileged role supported for this operation.

## HTTP request

To delete a role definition for a device management provider:

```http
DELETE /roleManagement/deviceManagement/roleDefinitions/{id}
```

To delete a role definition for a directory provider:

```http
DELETE /roleManagement/directory/roleDefinitions/{id}

```

To permanently delete a soft-deleted custom role definition for a directory provider:

```http
DELETE /roleManagement/directory/deletedItems/roleDefinitions/{id}
```

To delete a role definition for a Cloud PC provider:

```http
DELETE /roleManagement/cloudPc/roleDefinitions/{id}

```

To delete a role definition for a Defender provider:

```http
DELETE /roleManagement/defender/roleDefinitions/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Example 1: Soft-delete a **unifiedRoleDefinition** resource for a directory provider

### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/roleManagement/directory/roleDefinitions/f189965f-f560-4c59-9101-933d4c87a91a
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

## Example 2: Permanently delete a soft-deleted **unifiedRoleDefinition** resource for a directory provider

### Request

```http
DELETE https://graph.microsoft.com/beta/roleManagement/directory/deletedItems/roleDefinitions/a1b2c3d4-5678-90ab-cdef-1234567890ab
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

## Example 3: Delete a **unifiedRoleDefinition** resource for a Cloud PC provider

### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/roleManagement/cloudPC/roleDefinitions/b7f5ddc1-b7dc-4d37-abce-b9d6fc15ffff
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

## Example 4: Delete a **unifiedRoleDefinition** resource for a Defender provider

### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/roleManagement/defender/roleDefinitions/f189965f-f560-4c59-9101-933d4c87a91a
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/unifiedroledefinition-delete?view=graph-rest-1.0&accept=text/markdown)
