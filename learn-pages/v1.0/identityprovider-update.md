---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-05-14T00:20:00.0000000Z
git_commit_id: ebcc90c614c965aed201b7442bf7cc9bec8571cf
---

# Update identityProvider - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Caution

This identity provider API is deprecated and will stop returning data after March, 2023. Please use the new [identity provider API](/en-us/graph/api/resources/identityproviderbase).

Update properties in an existing [identityProvider](resources/identityprovider).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IdentityProvider.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IdentityProvider.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *External Identity Provider Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /identityProviders/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, provide a JSON object with one or more properties that need to be updated.

| Property | Type | Description |
| --- | --- | --- |
| clientId | String | The client ID for the application. This is the client ID obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application. This is the client secret obtained when registering the application with the identity provider. |
| name | String | The display name of the identity provider. |

## Response

If successful, this method returns `204 No Content` response code. If unsuccessful, a `4xx` error will be returned with specific details.

## Example

The following example updates the definition of the token lifetime **identityProvider** and sets it as the organization default.

### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/identityProviders/Amazon-OAuth
Content-type: application/json

{
    "clientSecret": "1111111111111"
}
```

---

### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/identityprovider-update?view=graph-rest-beta&accept=text/markdown)
