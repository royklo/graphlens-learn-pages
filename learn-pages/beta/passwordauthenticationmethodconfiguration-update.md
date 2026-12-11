---
updated_at: 2026-12-10T06:20:00.0000000Z
---

# Update passwordAuthenticationMethodConfiguration - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the [passwordAuthenticationMethodConfiguration](resources/passwordauthenticationmethodconfiguration) object in the tenant's [authentication methods policy](resources/authenticationmethodspolicy).

Set **allowPasswordChangeAfterSecureSignIn** to `true` to allow users who are registered only for passwordless authentication methods to change their password through the **My Sign-ins** portal. This setting applies tenant-wide, without group-level or password-profile-level targeting. This property is supported in workforce tenants only; it isn't supported in external tenants.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.AuthenticationMethod | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.AuthenticationMethod | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Authentication Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /policies/authenticationMethodsPolicy/authenticationMethodConfigurations/Password
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

Include `@odata.type` with a value of `#microsoft.graph.passwordAuthenticationMethodConfiguration` in the request body.

| Property | Type | Description |
| --- | --- | --- |
| allowPasswordChangeAfterSecureSignIn | Boolean | Whether users who are registered only for passwordless authentication methods can change their password through the My Sign-ins portal. The default value is `false`. Not nullable. If omitted from the request, its existing value remains unchanged. Supported in workforce tenants only. |

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Request

The following example enables password changes through My Sign-ins for users who are registered only for passwordless authentication methods.

```http
PATCH https://graph.microsoft.com/beta/policies/authenticationMethodsPolicy/authenticationMethodConfigurations/Password
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.passwordAuthenticationMethodConfiguration",
  "allowPasswordChangeAfterSecureSignIn": true
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```