---
ms.date: 2024-11-16T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update identityProvider - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of the specified external identity provider configured in the tenant.

Among the types of providers derived from identityProviderBase, in Microsoft Entra, this operation can update a [socialIdentityProvider](resources/socialidentityprovider), [appleManagedIdentityProvider](resources/applemanagedidentityprovider) (external tenant only), or an [oidcIdentityProvider](resources/oidcidentityprovider) (external tenant only) resource.

In Azure AD B2C, this operation can update a [socialIdentityProvider](resources/socialidentityprovider), [appleManagedIdentityProvider](resources/applemanagedidentityprovider), [builtinIdentityProvider](resources/builtinidentityprovider), or an [openIdConnectIdentityProvider](resources/openidconnectidentityprovider) resource.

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
PATCH /identity/identityProviders/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In Microsoft Entra External ID, provide a JSON object the request body with one or more properties that need to be updated for a [socialIdentityProvider](resources/socialidentityprovider)[appleManagedIdentityProvider](resources/applemanagedidentityprovider), or [oidcIdentityProvider](resources/oidcidentityprovider) object.

In Azure AD B2C, provide a JSON object the request body with one or more properties that need to be updated for a [socialIdentityProvider](resources/socialidentityprovider), [appleManagedIdentityProvider](resources/applemanagedidentityprovider), or an [openIdConnectIdentityProvider](resources/openidconnectidentityprovider) object.

### socialIdentityProvider object

| Property | Type | Description |
| --- | --- | --- |
| clientId | String | The client identifier for the application obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application that is obtained when the application is registered with the identity provider. This is write-only. A read operation returns `****`. |
| displayName | String | The display name of the identity provider. |
| identityProviderType | String | For external and workforce tenants, possible values: `Facebook`, `Google`.For Azure AD B2C tenants, possible values: `Microsoft`, `Google`, `Amazon`, `LinkedIn`, `Facebook`, `GitHub`, `Twitter`, `Weibo`, `QQ`, `WeChat`. |

### appleManagedIdentityProvider object

| Property | Type | Description |
| --- | --- | --- |
| certificateData | String | The certificate data which is a long string of text from the certificate, can be null. |
| developerId | String | The Apple developer identifier. |
| displayName | String | The display name of the identity provider. |
| keyId | String | The Apple key identifier. |
| serviceId | String | The Apple service identifier. |

### openIdConnectIdentityProvider object

| Property | Type | Description |
| --- | --- | --- |
| claimsMapping | [claimsMapping](resources/claimsmapping) | After the OIDC provider sends an ID token back to Microsoft Entra ID, Microsoft Entra ID needs to be able to map the claims from the received token to the claims that Microsoft Entra ID recognizes and uses. This complex type captures that mapping. |
| clientId | String | The client identifier for the application obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application obtained when registering the application with the identity provider. The clientSecret has a dependency on **responseType**. <br>- When **responseType** is `code`, a secret is required for the auth code exchange.<br>- When **responseType** is `id_token` the secret is not required because there is no code exchange in the authentication pipeline. In this mode, the id\_token is returned directly from the authorization response. |
| displayName | String | The display name of the identity provider. |
| domainHint | String | The domain hint can be used to skip directly to the sign in page of the specified identity provider, instead of having the user make a selection among the list of available identity providers. |
| metadataUrl | String | The URL for the metadata document of the OpenID Connect identity provider. Every OpenID Connect identity provider describes a metadata document that contains most of the information required to perform sign-in. This includes information such as the URLs to use and the location of the service's public signing keys. The OpenID Connect metadata document is always located at an endpoint that ends in `.well-known/openid-configuration`. Provide the metadata URL for the OpenID Connect identity provider you add. |
| responseMode | String | The response mode defines the method used to send data back from the custom identity provider to Azure AD B2C. Possible values: `form_post`, `query`. |
| responseType | String | The response type describes the type of information sent back in the initial call to the authorization\_endpoint of the custom identity provider. Possible values: `code` , `id_token` , `token`. |
| scope | String | Scope defines the information and permissions you are looking to gather from your custom identity provider. |

### oidcIdentityProvider object

| Property | Type | Description |
| --- | --- | --- |
| clientAuthentication | [clientAuthentication](resources/oidcclientauthentication) | The client authentication settings.- use **oidcClientSecretAuthentication** type for setting up your identity provider with `client_secret_post` or `client_secret_jwt authentication` methods.<br>- use **oidcPrivateJwtKeyClientAuthentication** type for setting up your identity provider with `private_key_jwt` authentication method.<br>- Due to security reasons, `client_secret_basic` authentication method is not supported. |
| clientId | String | The client ID for the application obtained when registering the application with the identity provider. |
| displayName | String | The display name of the identity provider. |
| inboundclaimMapping | [inboundclaimMapping](resources/oidcinboundclaimmappingoverride) | After the OIDC provider sends an ID token back to Microsoft Entra External ID, Microsoft Entra External ID needs to be able to map the claims from the received token to the claims that Microsoft Entra ID recognizes and uses. This complex type captures that mapping. |
| issuer | String | The issuer URI. Issuer URI is a case-sensitive URL using https scheme contains scheme, host, and optionally, port number and path components and no query or fragment components.**Note:** Configuring other Microsoft Entra tenants as an external identity provider is currently not supported. As a result, the `microsoftonline.com` domain in the issuer URI is not accepted. |
| responseType | String | The response type describes the type of information sent back in the initial call to the authorization\_endpoint of the custom identity provider. Possible values: `code` , `id_token` , `token`. |
| scope | String | Scope defines the information and permissions you are looking to gather from your custom identity provider. |
| wellKnownEndpoint | String | The URL for the metadata document of the OpenID Connect identity provider. Every OpenID Connect identity provider describes a metadata document that contains most of the information required to perform sign-in. This includes information such as the URLs to use and the location of the service's public signing keys. The OpenID Connect metadata document is always located at an endpoint that ends in `.well-known/openid-configuration`.**Note:** The metadata document should, at minimum, contain the following properties: `issuer`, `authorization_endpoint`, `token_endpoint`, `token_endpoint_auth_methods_supported`, `response_types_supported`, `subject_types_supported` and `jwks_uri`. Visit [OpenID Connect Discovery](https://openid.net/specs/openid-connect-discovery-1_0.html) specifications for more details. |

## Response

If successful, this method returns a `204 No Content` response code. If unsuccessful, a `4xx` error will be returned with specific details.

## Examples

### Example 1: Update a **social identity provider**

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/identityProviders/Amazon-OAUTH
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.socialIdentityProvider",
  "clientSecret": "4294967296"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Update an **Apple identity provider**

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/identityProviders/Apple-Managed-OIDC
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.socialIdentityProvider",
  "displayName": "Apple"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 3: Update an **OpenID Connect identity provider** (Azure AD B2C tenant)

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/identityProviders/Contoso-OIDC-00001111-aaaa-2222-bbbb-3333cccc4444
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.openIdConnectIdentityProvider",
  "responseType": "id_token"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 4: Update an **OpenID Connect identity provider** (external tenant)

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/identityProviders/ContosoOIDCIdentityProvider
Content-type: application/json

{
  "@odata.type": "#microsoft.graph.oidcIdentityProvider",
  "displayName": "Contoso"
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

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identityproviderbase-update?view=graph-rest-1.0&accept=text/markdown)
