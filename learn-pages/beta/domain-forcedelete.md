---
ms.date: 2024-10-25T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# domain: forceDelete - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a domain using an asynchronous operation.

Before performing this operation, you must update or remove any references to **Exchange** as the provisioning service.

The following actions are performed as part of this operation:

- Renames the UPN, EmailAddress, and ProxyAddress of users with references to the deleted domain.
- Renames the EmailAddress of groups with references to the deleted domain.
- Renames the identifierUris of applications with references to the deleted domain.
- If the number of objects to be renamed is greater than 1,000, an error is returned.
- If one of the applications to be renamed is a multitenant app, an error is returned.

After the domain deletion completes, API operations for the deleted domain return a 404 HTTP response code. To verify deletion of a domain, you can perform a [get domain](domain-get). If the domain was successfully deleted, a 404 HTTP response code is returned in the response.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Domain.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Domain.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Domain Name Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /domains/{id}/forceDelete
```

> 
> For {id}, specify the domain with its fully qualified domain name.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| disableUserAccounts | Boolean | Option to disable renamed user accounts. If a user account is disabled, the user isn't allowed to sign in.`true` (default) - User accounts renamed as part of this operation are disabled.`false` - User accounts renamed as part of this operation aren't disabled. |

## Response

If successful, this method returns `200 OK` response code.

## Example

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/domains/contoso.com/forceDelete
Content-type: application/json

{
  "disableUserAccounts": true
}
```

---

### Response

```http
HTTP/1.1 200 OK
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/domain-forcedelete?view=graph-rest-1.0&accept=text/markdown)
