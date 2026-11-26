---
ms.date: 2026-06-05T00:00:00.0000000Z
updated_at: 2026-11-07T00:45:00.0000000Z
git_commit_id: 97ce424521daf030cd5c2d42432c3601ac1d350e
---

# Permanently delete item (directory object) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Permanently delete a recently deleted directory object from [deleted items](resources/directory). The following types are supported:

- [application](resources/application)
- [agentIdentityBlueprint](resources/agentidentityblueprint)
- [agentIdentity](resources/agentidentity)
- [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal)
- [agentUser](resources/agentuser)
- [certificateBasedAuthPki](resources/certificatebasedauthpki)
- [certificateAuthorityDetail](resources/certificateauthoritydetail)
- [device](resources/device)
- [externalUserProfile](resources/externaluserprofile)
- [group](resources/group)
- [pendingExternalUserProfile](resources/pendingexternaluserprofile)
- [servicePrincipal](resources/serviceprincipal)
- [user](resources/user)

After an item is permanently deleted, it **cannot** be restored.

Administrative units **cannot** be permanently deleted by using the **deletedItems** API. Soft-deleted administrative units will be permanently deleted 30 days after initial deletion unless they are restored.

Important

Hard deletion protection blocks permanent deletion of a protected [user](resources/user) (excluding on-premises synchronized users), cloud-only [group](resources/group), [application](resources/application), or [servicePrincipal](resources/serviceprincipal) for the first seven days after soft deletion. Protection is enabled by setting **isHardDeleteProtectionEnabled** to `true` on an existing object and can't be disabled.

The object can still be soft deleted and [restored](directory-deleteditems-restore). If a protected object is restored and then soft deleted again, a new seven-day protection period begins. After the protection period expires, an authorized caller can permanently delete the object.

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
| [externalUserProfile](resources/externaluserprofile) | ExternalUserProfile.ReadWrite.All | Not supported | ExternalUserProfile.ReadWrite.All |
| [certificateBasedAuthPki](resources/certificatebasedauthpki) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |
| [certificateAuthorityDetail](resources/certificateauthoritydetail) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |
| [device](resources/device) | Device.ReadWrite.All | Not supported. | Device.ReadWrite.All |
| [group](resources/group) | Group.ReadWrite.All | Not supported. | Not supported. |
| [pendingExternalUserProfile](resources/pendingexternaluserprofile) | PendingExternalUserProfile.ReadWrite.All | Not supported | PendingExternalUserProfile.ReadWrite.All |
| [servicePrincipal](resources/serviceprincipal) | Application.ReadWrite.All | Not supported. | Application.ReadWrite.OwnedBy |
| [user](resources/user) | User.DeleteRestore.All | Not supported. | User.DeleteRestore.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Agent identities, agent identity blueprints, and agent identity blueprint principals: Agent ID Administrator
- Administrative units: Directory Readers (read-only), Global Readers (read-only), Privileged Role Administrator
- Applications: Hybrid Identity Administrator, Cloud Application Administrator, Application Administrator
- Devices: Cloud Device Administrator, Intune Administrator, Windows 365 Administrator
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

If hard deletion protection is enabled and the object is still within the seven-day protection period, this method returns `409 Conflict` with the `Request_ConflictingRequest` error code. Wait until the protection period expires before trying to permanently delete the object.

## Examples

### Example 1: Permanently delete an item

#### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/directory/deletedItems/46cc6179-19d0-473e-97ad-6ff84347bbbb
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Attempt to permanently delete a protected item

#### Request

The following request attempts to permanently delete an object with **isHardDeleteProtectionEnabled** set to `true` before its seven-day protection period expires.

```http
DELETE https://graph.microsoft.com/beta/directory/deletedItems/46cc6179-19d0-473e-97ad-6ff84347bbbb
```

#### Response

```http
HTTP/1.1 409 Conflict
Content-Type: application/json

{
  "error": {
    "code": "Request_ConflictingRequest",
    "message": "The object cannot be permanently deleted because isHardDeleteProtectionEnabled is set to true.",
    "innerError": {
      "date": "2026-10-30T12:00:00",
      "request-id": "a9ee5607-56bd-4ce1-bcf5-66a11c8358b0",
      "client-request-id": "7fc3fe7b-2070-4f3f-8b0c-949ae8c03509"
    }
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/directory-deleteditems-delete?view=graph-rest-1.0&accept=text/markdown)
