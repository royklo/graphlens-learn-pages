---
ms.date: 2025-11-17T00:00:00.0000000Z
updated_at: 2026-05-01T00:34:00.0000000Z
git_commit_id: 1c8bb7f8a1281da6c497288bc62ff4025097fbe5
---

# Permanently delete item (directory object) - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Permanently delete a recently deleted directory object from [deleted items](resources/directory). The following types are supported:

- [application](resources/application)
- [agentIdentityBlueprint](resources/agentidentityblueprint)
- [agentIdentity](resources/agentidentity)
- [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal)
- [agentUser](resources/agentuser)
- [certificateBasedAuthPki](resources/certificatebasedauthpki)
- [certificateAuthorityDetail](resources/certificateauthoritydetail)
- [group](resources/group)
- [servicePrincipal](resources/serviceprincipal)
- [user](resources/user)

After an item is permanently deleted, it **cannot** be restored.

Administrative units **cannot** be permanently deleted by using the **deletedItems** API. Soft-deleted administrative units will be permanently deleted 30 days after initial deletion unless they are restored.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

The following table shows the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [application](resources/application) | Application.ReadWrite.All | Not supported. | Application.ReadWrite.OwnedBy |
| [agentIdentity](resources/agentidentity) | AgentIdentity.ReadWrite.All | Not supported. | AgentIdentity.ReadWrite.All |
| [agentIdentityBlueprint](resources/agentidentityblueprint) | AgentIdentityBlueprint.ReadWrite.All | Not supported. | AgentIdentityBlueprint.ReadWrite.All |
| [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) | AgentIdentityBlueprintPrincipal.ReadWrite.All | Not supported. | AgentIdentityBlueprintPrincipal.ReadWrite.All |
| [agentUser](resources/agentuser) | AgentIdUser.ReadWrite.IdentityParentedBy | Not supported. | AgentIdUser.ReadWrite.IdentityParentedBy |
| [certificateBasedAuthPki](resources/certificatebasedauthpki) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |
| [certificateAuthorityDetail](resources/certificateauthoritydetail) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |
| [group](resources/group) | Group.ReadWrite.All | Not supported. | Not supported. |
| [servicePrincipal](resources/serviceprincipal) | Application.ReadWrite.All | Not supported. | Application.ReadWrite.OwnedBy |
| [user](resources/user) | User.DeleteRestore.All | Not supported. | User.DeleteRestore.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Agent identities, agent identity blueprints, and agent identity blueprint principals: Agent ID Administrator
- Administrative units: Directory Readers (read-only), Global Readers (read-only), Privileged Role Administrator
- Applications: Hybrid Identity Administrator, Cloud Application Administrator, Application Administrator
- External user profiles: Global Reader (read-only), Skype for Business Administrator, Teams Administrator
- Groups: Groups Administrator (except for role-assignable groups), User Administrator (except for role-assignable groups), Privileged Role Administrator (least privileged role for role-assignable groups)
- Pending external user profiles: Global Reader (read-only), Skype for Business Administrator, Teams Administrator
- Service principals: Hybrid Identity Administrator, Cloud Application Administrator, Application Administrator
- Users: Authentication Administrator, Privileged Authentication Administrator, User Administrator. However, to restore users with privileged administrator roles:
    - In delegated scenarios, the app must be assigned the *Directory.AccessAsUser.All* delegated permission, and the calling user must also be assigned a higher privileged administrator role as indicated in [Who can perform sensitive actions?](/en-us/graph/api/resources/users#who-can-perform-sensitive-actions).
    - In app-only scenarios and in addition to being granted the *User.ReadWrite.All* application permission, the app must be assigned a higher privileged administrator role as indicated in [Who can perform sensitive actions?](/en-us/graph/api/resources/users#who-can-perform-sensitive-actions).

## HTTP request

```http
DELETE /directory/deletedItems/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Example

### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/v1.0/directory/deletedItems/{object-id}
```

---

### Response

Note: The response object shown here might be shortened for readability.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/directory-deleteditems-delete?view=graph-rest-beta&accept=text/markdown)
