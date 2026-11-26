---
ms.date: 2024-10-25T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Delete domain - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Delete a domain from a tenant.

> 
> **Important:**
> 
> - Deleted domains are not recoverable.
> - Attempts to delete will fail if there are any resources or objects still dependent on the domain. You can find all dependent resources by using the [List domainNameReferences](domain-list-domainnamereferences) API.
> 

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
DELETE /domains/{id}
```

> 
> For {id}, specify the domain with its fully qualified domain name.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return a response body.

## Example

### Request

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/v1.0/domains/contoso.com
```

---

### Response

Note: The response object shown here might be shortened for readability.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/domain-delete?view=graph-rest-beta&accept=text/markdown)
