---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update identityProvider - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

This identity provider API is deprecated and will stop returning data after March, 2023. Please use the new [identity provider API](/en-us/graph/api/resources/identityproviderbase).

Update the properties of an [identityProvider](resources/identityprovider) object.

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

In the request body, provide a JSON object with one or more properties that need to be updated for an [identityProvider](resources/identityprovider) or [openIdConnectProvider](resources/openidconnectprovider) (only for Azure AD B2C) object.

### identityProvider object

| Property | Type | Description |
| --- | --- | --- |
| clientId | String | The client ID for the application. This is the client ID obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application. This is the client secret obtained when registering the application with the identity provider. |
| name | String | The display name of the identity provider. |
| type | String | The identity provider type.<br>For B2B scenario:GoogleFacebook<br><br>For B2C scenario:MicrosoftGoogleAmazonLinkedInFacebookGitHubTwitterWeiboQQWeChatOpenIDConnect |

### openIdConnectProvider object

| Property | Type | Description |
| --- | --- | --- |
| clientId | String | The client ID for the application. This is the client ID obtained when registering the application with the identity provider. |
| clientSecret | String | The client secret for the application. This is the client secret obtained when registering the application with the identity provider. |
| name | String | The display name of the identity provider. |
| type | String | The identity provider type. The value must be `OpenIdConnect`. |
| claimsMapping | [claimsMapping](resources/claimsmapping) | After the OIDC provider sends an ID token back to Microsoft Entra ID, Microsoft Entra ID needs to be able to map the claims from the received token to the claims that Microsoft Entra ID recognizes and uses. This complex type captures that mapping. |
| domainHint | String | The domain hint can be used to skip directly to the sign in page of the specified identity provider, instead of having the user make a selection among the list of available identity providers. |
| metadataUrl | String | The URL for the metadata document of the OpenID Connect identity provider. |
| responseMode | String | Defines the method that should be used to send the data back from the custom identity provider to Azure AD B2C. The following response modes can be used: <br>`form_post`: This response mode is recommended for best security. The response is transmitted via the HTTP POST method, with the code or token being encoded in the body using the application/x-www-form-urlencoded format.`query`: The code or token is returned as a query parameter. |
| responseType | String | Describes what kind of information is sent back in the initial call to the authorization\_endpoint of the custom identity provider. The following response types can be used:<br>`code`: As per the authorization code flow, a code will be returned back to Azure AD B2C. Azure AD B2C proceeds to call the token\_endpoint to exchange the code for the token.`id_token`: An ID token is returned back to Azure AD B2C from the custom identity provider.`token`: An access token is returned back to Azure AD B2C from the custom identity provider. (This value is not supported by Azure AD B2C at the moment) |
| scope | String | Scope defines the information and permissions you are looking to gather from your custom identity provider. |

## Response

If successful, this method returns a `204 No Content` response code. If unsuccessful, a `4xx` error will be returned with specific details.

## Examples

### Example 1: Update a specific **identityProvider**

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identityProviders/Amazon-OAuth
Content-type: application/json

{
  "clientSecret": "1111111111111"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Update a specific **openIDConnectProvider** (only for Azure AD B2C)

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identityProviders/OIDC-V1-MyTest-085a8a0c-58cb-4b6d-8e07-1328ea404e1a
Content-type: application/json

{
  "responseType": "id_token"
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

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identityprovider-update?view=graph-rest-1.0&accept=text/markdown)
