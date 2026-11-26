---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-05-14T00:20:00.0000000Z
git_commit_id: ebcc90c614c965aed201b7442bf7cc9bec8571cf
---

# Create identityProvider - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Caution

This identity provider API is deprecated and will stop returning data after March, 2023. Please use the new [identity provider API](/en-us/graph/api/resources/identityproviderbase).

Create a new [identityProvider](resources/identityprovider) by specifying display name, identityProvider type, client ID, and client secret.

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
POST /identityProviders
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, provide a JSON representation of [identityProvider](resources/identityprovider) object. All the properties listed in the following table are required.

| Property | Type | Description |
| --- | --- | --- |
| clientId | String | The client ID for the application. This is the client ID obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application. This is the client secret obtained when registering the application with the identity provider. |
| name | String | The display name of the identity provider. |
| type | String | The identity provider type. It must be one of the following values for B2C Scenarios: <br>MicrosoftGoogleAmazonLinkedInFacebookGitHubTwitterWeiboQQWeChat<br>For B2B it can only be Google |

## Response

If successful, this method returns `201 Created` response code and [identityProvider](resources/identityprovider) object in the response body. If unsuccessful, a `4xx` error will be returned with specific details.

## Example

The following example creates an **identityProvider**.

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/identityProviders
Content-type: application/json

{
    "name": "Login with Amazon",
    "type": "Amazon",
    "clientId": "56433757-cadd-4135-8431-2c9e3fd68ae8",
    "clientSecret": "000000000000"
}
```

---

### Response

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "id": "Amazon-OAUTH",
    "name": "Login with Amazon",
    "type": "Amazon",
    "clientId": "56433757-cadd-4135-8431-2c9e3fd68ae8",
    "clientSecret": "*****"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/identityprovider-post-identityproviders?view=graph-rest-beta&accept=text/markdown)
